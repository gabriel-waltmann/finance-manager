using System.Globalization;
using System.Text.RegularExpressions;
using FinanceManager.Application.Abstractions.Statements;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Domain.Investments;
using FinanceManager.Infrastructure.Parsing;
using UglyToad.PdfPig;

namespace FinanceManager.Infrastructure.Statements;

// Reads the Nubank "Extrato de Custódia" PDF. The statement holds personal data:
// its text is never logged, and any failure surfaces only as StatementNotRecognizedException.
public sealed partial class NubankCustodyStatementParser : IStatementParser
{
  private const string Institution = "Nubank";
  private const double LineTolerance = 2.0;

  private const string CaixinhaSection = "Caixinhas";
  private const string TesouroSection = "Tesouro Direto";
  private const string BolsaSection = "Bolsa de Valores";
  private const string OverallSection = "Total geral";
  private static readonly string[] SummarySections =
    [CaixinhaSection, TesouroSection, BolsaSection, OverallSection];

  private enum State { Idle, Summary, Caixinha, Tesouro, Bolsa }

  private sealed record Totals(decimal Gross, decimal Net);

  public ParsedStatement Parse(byte[] content) => ParseLines(ExtractLines(content));

  internal static IReadOnlyList<IReadOnlyList<string>> ExtractLines(byte[] content)
  {
    try
    {
      using var document = PdfDocument.Open(content);
      return document.GetPages().Select(page => (IReadOnlyList<string>)ToLines(page)).ToList();
    }
    catch (Exception exception)
    {
      throw new StatementNotRecognizedException(exception);
    }
  }

  internal ParsedStatement ParseLines(IReadOnlyList<IReadOnlyList<string>> pages)
  {
    try
    {
      return ParseLinesCore(pages);
    }
    catch (StatementNotRecognizedException)
    {
      throw;
    }
    catch (Exception)
    {
      // Parse errors (an impossible date, an oversized number) quote the statement's
      // text in their message, so they are replaced, not wrapped, to keep it out of logs.
      throw new StatementNotRecognizedException();
    }
  }

  private static ParsedStatement ParseLinesCore(IReadOnlyList<IReadOnlyList<string>> pages)
  {
    var date = ReadStatementDate(pages);
    var rows = new List<StatementRow>();
    var summary = new Dictionary<string, Totals>();
    var state = State.Idle;
    string? boxName = null;
    var boxHasRow = false;
    var tesouroPrefix = new List<string>();
    var tesouroRowIndex = -1;

    foreach (var line in pages.SelectMany(StripPageChrome))
    {
      if (line == "Resumo da posição consolidada")
      {
        state = State.Summary;
        continue;
      }

      if (state == State.Summary)
      {
        if (ReadSummaryLine(line, summary) == OverallSection)
        {
          state = State.Idle;
        }

        continue;
      }

      var caixinha = CaixinhaHeading().Match(line);
      if (caixinha.Success)
      {
        state = State.Caixinha;
        boxName = caixinha.Groups[1].Value.Trim();
        boxHasRow = false;
        continue;
      }

      if (line == "Custódia em Tesouro Direto")
      {
        state = State.Tesouro;
        tesouroPrefix.Clear();
        tesouroRowIndex = -1;
        continue;
      }

      if (line == "Custódia em Bolsa de Valores")
      {
        state = State.Bolsa;
        continue;
      }

      if (line == "Total" || line.StartsWith("Total ", StringComparison.Ordinal))
      {
        state = State.Idle;
        continue;
      }

      if (state != State.Idle && IsColumnHeader(line))
      {
        tesouroPrefix.Clear();
        continue;
      }

      var amounts = AmountToken().Matches(line);
      switch (state)
      {
        case State.Caixinha:
          if (amounts.Count == 0)
          {
            break;
          }

          if (amounts.Count != 4 || boxHasRow)
          {
            throw new StatementNotRecognizedException();
          }

          rows.Add(new StatementRow(
            InvestmentType.Caixinha,
            boxName!,
            null,
            Institution,
            null,
            ReadLiquidity(line, amounts),
            new PositionValues(
              null,
              null,
              Amount(amounts[0]),
              Amount(amounts[1]),
              Amount(amounts[2]),
              0m
            )
          ));
          boxHasRow = true;
          break;

        case State.Tesouro:
          if (amounts.Count == 0)
          {
            if (YearOnly().IsMatch(line) && tesouroRowIndex >= 0)
            {
              var previous = rows[tesouroRowIndex];
              rows[tesouroRowIndex] = previous with { Name = $"{previous.Name} {line}".Trim() };
              tesouroRowIndex = -1;
            }
            else
            {
              tesouroPrefix.Add(line);
            }

            break;
          }

          var maturity = MaturityDate().Match(line);
          if (!maturity.Success || amounts.Count != 7)
          {
            throw new StatementNotRecognizedException();
          }

          rows.Add(new StatementRow(
            InvestmentType.TesouroDireto,
            string.Join(' ', tesouroPrefix).Trim(),
            null,
            Institution,
            DateTime.ParseExact(maturity.Value, "dd/MM/yyyy", CultureInfo.InvariantCulture),
            ReadLiquidity(line, amounts),
            new PositionValues(
              Amount(amounts[0]),
              Amount(amounts[1]),
              Amount(amounts[2]),
              Amount(amounts[3]),
              Amount(amounts[4]),
              Amount(amounts[5])
            )
          ));
          tesouroPrefix.Clear();
          tesouroRowIndex = rows.Count - 1;
          break;

        case State.Bolsa:
          if (amounts.Count == 0)
          {
            break;
          }

          var ticker = Ticker().Match(line);
          if (!ticker.Success || amounts.Count != 2 || amounts[0].Index < ticker.Index)
          {
            throw new StatementNotRecognizedException();
          }

          var (type, name) = ReadBolsaName(line[..ticker.Index].Trim());
          rows.Add(new StatementRow(
            type,
            name,
            ticker.Groups[1].Value,
            Institution,
            null,
            ReadLiquidity(line, amounts),
            new PositionValues(Amount(amounts[0]), null, Amount(amounts[1]), 0m, 0m, 0m)
          ));
          break;
      }
    }

    if (rows.Count == 0 || rows.Any(row => row.Name.Length == 0))
    {
      throw new StatementNotRecognizedException();
    }

    CheckTotals(rows, summary);
    return new ParsedStatement(date, rows);
  }

  private static List<string> ToLines(UglyToad.PdfPig.Content.Page page)
  {
    var lines = new List<string>();
    var current = new List<UglyToad.PdfPig.Content.Word>();
    double? lineBottom = null;

    foreach (var word in page.GetWords().OrderByDescending(word => word.BoundingBox.Bottom))
    {
      if (lineBottom is not null && Math.Abs(word.BoundingBox.Bottom - lineBottom.Value) > LineTolerance)
      {
        lines.Add(JoinLine(current));
        current.Clear();
        lineBottom = null;
      }

      lineBottom ??= word.BoundingBox.Bottom;
      current.Add(word);
    }

    if (current.Count > 0)
    {
      lines.Add(JoinLine(current));
    }

    return lines;
  }

  private static string JoinLine(IEnumerable<UglyToad.PdfPig.Content.Word> words) =>
    string.Join(' ', words.OrderBy(word => word.BoundingBox.Left).Select(word => word.Text));

  private static DateTime ReadStatementDate(IReadOnlyList<IReadOnlyList<string>> pages)
  {
    foreach (var line in pages.SelectMany(page => page))
    {
      var match = StatementDate().Match(line);
      if (match.Success)
      {
        return DateTime.ParseExact(
          match.Groups[1].Value,
          "dd/MM/yyyy",
          CultureInfo.InvariantCulture
        );
      }
    }

    throw new StatementNotRecognizedException();
  }

  // Drops the title, holder name, and CPF at the top of each page (everything up to
  // the CPF line) and the validation footer at the bottom.
  private static IEnumerable<string> StripPageChrome(IReadOnlyList<string> page)
  {
    var cpfLine = -1;
    for (var index = 0; index < page.Count; index++)
    {
      if (Cpf().IsMatch(page[index]))
      {
        cpfLine = index;
        break;
      }
    }

    foreach (var line in page.Skip(cpfLine + 1))
    {
      if (line.StartsWith("DOCUMENTO VALIDADO", StringComparison.Ordinal))
      {
        yield break;
      }

      yield return line.Trim();
    }
  }

  private static bool IsColumnHeader(string line) =>
    line.Contains("Tipo de Ativo", StringComparison.Ordinal) ||
    line.Contains("Taxa B3", StringComparison.Ordinal) ||
    line == "(R$)";

  // Reads one line of the page-1 summary table and returns the section it totals,
  // or null for a text-only line such as the column header.
  private static string? ReadSummaryLine(string line, Dictionary<string, Totals> summary)
  {
    var amounts = AmountToken().Matches(line);
    if (amounts.Count == 0)
    {
      return null;
    }

    var section = SummarySections.FirstOrDefault(name =>
      line.StartsWith(name + " ", StringComparison.Ordinal)
    );
    if (section is null ||
      amounts.Count != 4 ||
      !summary.TryAdd(section, new Totals(Amount(amounts[0]), Amount(amounts[3]))))
    {
      throw new StatementNotRecognizedException();
    }

    return section;
  }

  private static void CheckTotals(IReadOnlyList<StatementRow> rows, Dictionary<string, Totals> summary)
  {
    if (!summary.TryGetValue(OverallSection, out var overall))
    {
      throw new StatementNotRecognizedException();
    }

    CheckSection(rows.Where(row => row.Type == InvestmentType.Caixinha), summary.GetValueOrDefault(CaixinhaSection));
    CheckSection(rows.Where(row => row.Type == InvestmentType.TesouroDireto), summary.GetValueOrDefault(TesouroSection));
    CheckSection(
      rows.Where(row => row.Type is InvestmentType.Fii or InvestmentType.Stock or InvestmentType.Other),
      summary.GetValueOrDefault(BolsaSection)
    );
    CheckSection(rows, overall);
  }

  private static void CheckSection(IEnumerable<StatementRow> rows, Totals? expected)
  {
    expected ??= new Totals(0m, 0m);
    var values = rows.Select(row => row.Position).ToList();
    var gross = values.Sum(value => value.GrossBalance);
    var net = values.Sum(value => value.GrossBalance - value.IncomeTax - value.Iof - value.Fees);

    if (gross != expected.Gross || net != expected.Net)
    {
      throw new StatementNotRecognizedException();
    }
  }

  private static (InvestmentType Type, string Name) ReadBolsaName(string prefix)
  {
    const string fii = "Fundo Imobiliário (FII)";
    const string stock = "Ação brasileira";

    if (prefix.StartsWith(fii, StringComparison.Ordinal))
    {
      return (InvestmentType.Fii, prefix[fii.Length..].Trim());
    }

    if (prefix.StartsWith(stock, StringComparison.Ordinal))
    {
      return (InvestmentType.Stock, prefix[stock.Length..].Trim());
    }

    return (InvestmentType.Other, prefix);
  }

  private static int ReadLiquidity(string line, MatchCollection amounts)
  {
    var last = amounts[^1];
    var text = line[(last.Index + last.Length)..].Trim();

    if (text == "No mesmo dia")
    {
      return 0;
    }

    var days = LiquidityDays().Match(text);
    if (days.Success)
    {
      return int.Parse(days.Groups[1].Value, CultureInfo.InvariantCulture);
    }

    throw new StatementNotRecognizedException();
  }

  private static decimal Amount(Match match) => PtBrAmountParser.Parse(match.Value);

  [GeneratedRegex(@"(?<![\d.,])\d{1,3}(?:\.\d{3})*,\d+(?![\d,])")]
  private static partial Regex AmountToken();

  [GeneratedRegex(@"Custódia em: (\d{2}/\d{2}/\d{4})")]
  private static partial Regex StatementDate();

  [GeneratedRegex(@"\d{3}\.\d{3}\.\d{3}-\d{2}")]
  private static partial Regex Cpf();

  [GeneratedRegex(@"^Caixinha [""“](.+)[""”]$")]
  private static partial Regex CaixinhaHeading();

  [GeneratedRegex(@"^\d{4}$")]
  private static partial Regex YearOnly();

  [GeneratedRegex(@"\b\d{2}/\d{2}/\d{4}\b")]
  private static partial Regex MaturityDate();

  [GeneratedRegex(@"\(([A-Z]{4}\d{1,2})\)")]
  private static partial Regex Ticker();

  [GeneratedRegex(@"^Até (\d+) dias?\b")]
  private static partial Regex LiquidityDays();
}
