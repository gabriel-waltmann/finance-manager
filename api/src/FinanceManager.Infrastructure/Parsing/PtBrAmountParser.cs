using System.Globalization;

namespace FinanceManager.Infrastructure.Parsing;

public static class PtBrAmountParser
{
  private static readonly CultureInfo PtBr = new("pt-BR");

  public static decimal Parse(string amount)
  {
    var normalized = amount.Trim();

    if (normalized.StartsWith("-", StringComparison.Ordinal))
    {
      normalized = $"-{normalized[1..].TrimStart()}";
    }

    var culture = normalized.Contains(',')
      ? PtBr
      : CultureInfo.InvariantCulture;

    return decimal.Parse(normalized, NumberStyles.Number, culture);
  }
}
