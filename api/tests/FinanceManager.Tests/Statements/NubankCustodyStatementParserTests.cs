using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Domain.Investments;
using FinanceManager.Infrastructure.Statements;

namespace FinanceManager.Tests.Statements;

public sealed class NubankCustodyStatementParserTests
{
  private static readonly NubankCustodyStatementParser Parser = new();

  private static ParsedStatement Parse(List<List<string>> pages) => Parser.ParseLines(pages);

  private static void Replace(List<List<string>> pages, string oldLine, string newLine)
  {
    var page = pages.Single(lines => lines.Contains(oldLine));
    page[page.IndexOf(oldLine)] = newLine;
  }

  [Fact]
  public void Parses_every_row_and_type_from_the_fixture()
  {
    var statement = Parse(NubankCustodyFixture.Pages());

    Assert.Equal(new DateTime(2026, 12, 8), statement.Date);
    Assert.Collection(
      statement.Rows,
      row => Assert.Equal(
        new StatementRow(InvestmentType.Caixinha, "Reserva", null, "Nubank", null, 0,
          new PositionValues(null, null, 1000.00m, 10.00m, 0m, 0m)),
        row),
      row => Assert.Equal(
        new StatementRow(InvestmentType.Caixinha, "Viagem", null, "Nubank", null, 0,
          new PositionValues(null, null, 300.00m, 2.00m, 0.10m, 0m)),
        row),
      row => Assert.Equal(
        new StatementRow(InvestmentType.TesouroDireto, "Tesouro IPCA+ 2029", null, "Nubank",
          new DateTime(2029, 5, 15), 1, new PositionValues(0.02m, 90.00m, 100.00m, 2.50m, 0m, 0.20m)),
        row),
      row => Assert.Equal(
        new StatementRow(InvestmentType.Fii, "Fundo Exemplo Renda", "ABCD11", "Nubank", null, 2,
          new PositionValues(10.00m, null, 95.40m, 0m, 0m, 0m)),
        row),
      row => Assert.Equal(
        new StatementRow(InvestmentType.Stock, "Empresa Exemplo", "EXMP3", "Nubank", null, 2,
          new PositionValues(5.00m, null, 155.00m, 0m, 0m, 0m)),
        row)
    );
    Assert.All(statement.Rows, row => Assert.Equal("Nubank", row.Institution));
  }

  [Fact]
  public void Tesouro_name_is_joined_across_two_lines()
  {
    Assert.Equal("Tesouro IPCA+ 2029", Parse(NubankCustodyFixture.Pages()).Rows[2].Name);
  }

  [Fact]
  public void Extracts_tickers()
  {
    Assert.Equal(
      [null, null, null, "ABCD11", "EXMP3"],
      Parse(NubankCustodyFixture.Pages()).Rows.Select(row => row.Ticker).ToArray()
    );
  }

  [Fact]
  public void Totals_mismatch_throws_statement_not_recognized()
  {
    var pages = NubankCustodyFixture.Pages();
    Replace(pages, "Bolsa de Valores 250,40 0,00 0,00 250,40", "Bolsa de Valores 251,40 0,00 0,00 251,40");

    var exception = Assert.Throws<StatementNotRecognizedException>(() => Parse(pages));
    Assert.Equal("Statement layout not recognised.", exception.Message);
  }

  [Fact]
  public void Rows_split_across_pages_ignore_the_repeated_page_header()
  {
    var pages = NubankCustodyFixture.Pages();
    const string stockRow = "Ação brasileira Empresa Exemplo (EXMP3) 5,00 155,00 Até 2 dias úteis";
    pages[3].Remove(stockRow);
    pages[3].Remove("Total 250,40");
    pages.Add([
      .. NubankCustodyFixture.Chrome(),
      "Tipo de Ativo Emissor Quantidade Saldo bruto (R$) Disponível em",
      stockRow,
      "Total 250,40",
      NubankCustodyFixture.Footer,
      "Página 5 de 5"
    ]);

    var statement = Parse(pages);

    Assert.Equal(5, statement.Rows.Count);
    Assert.Equal("Empresa Exemplo", statement.Rows[4].Name);
    Assert.DoesNotContain(statement.Rows, row => row.Name.Contains("Maria"));
  }

  [Fact]
  public void Two_rows_in_one_caixinha_box_throw()
  {
    var pages = NubankCustodyFixture.Pages();
    var reservaRow = pages[1].IndexOf("RDB Resgate Imediato Nubank 1.000,00 10,00 0,00 990,00 No mesmo dia");
    pages[1].Insert(reservaRow + 1, "RDB Resgate Imediato Nubank 100,00 0,00 0,00 100,00 No mesmo dia");
    Replace(pages, "Caixinhas 1.300,00 12,00 0,10 1.287,90", "Caixinhas 1.400,00 12,00 0,10 1.387,90");
    Replace(pages, "Total geral 1.650,40 14,50 0,10 1.635,60", "Total geral 1.750,40 14,50 0,10 1.735,60");

    Assert.Throws<StatementNotRecognizedException>(() => Parse(pages));
  }

  [Fact]
  public void Unknown_liquidity_text_throws()
  {
    var pages = NubankCustodyFixture.Pages();
    Replace(
      pages,
      "RDB Resgate Imediato Nubank 300,00 2,00 0,10 297,90 No mesmo dia",
      "RDB Resgate Imediato Nubank 300,00 2,00 0,10 297,90 Em breve"
    );

    Assert.Throws<StatementNotRecognizedException>(() => Parse(pages));
  }

  [Fact]
  public void Notes_that_mention_a_section_outside_the_summary_are_ignored()
  {
    var pages = NubankCustodyFixture.Pages();
    pages.Add([
      .. NubankCustodyFixture.Chrome(),
      "Informações importantes",
      "Tesouro Direto - A Bolsa de Valores cobra uma taxa de custódia de 0,20% ao ano.",
      "Caixinhas rendem 100,00% do CDI.",
      NubankCustodyFixture.Footer
    ]);

    Assert.Equal(5, Parse(pages).Rows.Count);
  }

  [Fact]
  public void Missing_statement_date_throws()
  {
    var pages = NubankCustodyFixture.Pages();
    foreach (var page in pages)
    {
      page[0] = "Extrato de Custódia";
    }

    Assert.Throws<StatementNotRecognizedException>(() => Parse(pages));
  }

  [Fact]
  public void Impossible_statement_date_throws_statement_not_recognized()
  {
    var pages = NubankCustodyFixture.Pages();
    foreach (var page in pages)
    {
      page[0] = "Extrato de Custódia Custódia em: 31/02/2026";
    }

    Assert.Throws<StatementNotRecognizedException>(() => Parse(pages));
  }

  [Fact]
  public void Oversized_amount_throws_statement_not_recognized()
  {
    var pages = NubankCustodyFixture.Pages();
    Replace(
      pages,
      "RDB Resgate Imediato Nubank 300,00 2,00 0,10 297,90 No mesmo dia",
      "RDB Resgate Imediato Nubank 300,00 2,00 0,10 297,90 Até 99999999999 dias"
    );

    Assert.Throws<StatementNotRecognizedException>(() => Parse(pages));
  }

  [Fact]
  public void Parse_rejects_bytes_that_are_not_a_pdf()
  {
    Assert.Throws<StatementNotRecognizedException>(() => Parser.Parse([1, 2, 3]));
  }

  [Fact]
  public void Parses_the_mock_example_statement()
  {
    var path = Path.Combine(RepositoryFolder("examples"), "nubank-extrato-de-custodia.pdf");

    var statement = Parser.Parse(File.ReadAllBytes(path));

    var expected = Parse(NubankCustodyFixture.Pages());
    Assert.Equal(expected.Date, statement.Date);
    Assert.Equal(expected.Rows, statement.Rows);
  }

  [Fact]
  public void Parses_local_import_statement_when_present()
  {
    var imports = RepositoryFolder("imports");
    var path = Directory.Exists(imports)
      ? Directory.GetFiles(imports, "Nubank_Extrato_de_Custodia_*.pdf").FirstOrDefault()
      : null;
    if (path is null)
    {
      return;
    }

    var statement = Parser.Parse(File.ReadAllBytes(path));

    Assert.NotEmpty(statement.Rows);
  }

  private static string RepositoryFolder(string name)
  {
    var directory = new DirectoryInfo(AppContext.BaseDirectory);
    while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "api")))
    {
      directory = directory.Parent;
    }

    Assert.NotNull(directory);
    return Path.Combine(directory.FullName, name);
  }
}
