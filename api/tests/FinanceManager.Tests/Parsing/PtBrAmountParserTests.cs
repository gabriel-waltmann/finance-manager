using FinanceManager.Infrastructure.Parsing;

namespace FinanceManager.Tests.Parsing;

public sealed class PtBrAmountParserTests
{
  [Theory]
  [InlineData("1.234.567,89", "1234567.89")]
  [InlineData("0,02", "0.02")]
  [InlineData("- 12,50", "-12.50")]
  [InlineData("12.50", "12.50")]
  public void Parses_pt_br_and_invariant_amounts(string input, string expected)
  {
    Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), PtBrAmountParser.Parse(input));
  }
}
