using FinanceManager.Application.Investments.Statements;
using FinanceManager.Domain.Investments;

namespace FinanceManager.Tests.Application;

public sealed class StatementRowMatcherTests
{
  private static readonly DateTime Now = new(2026, 12, 9);

  private static Investment Candidate(
    InvestmentType type,
    string name,
    string? ticker = null,
    string institution = "Nubank"
  ) => Investment.Create(Guid.NewGuid(), type, name, ticker, institution, null, 0, Now);

  [Fact]
  public void Matches_by_ticker_ignoring_case()
  {
    var fund = Candidate(InvestmentType.Fii, "Old fund name", "ABCD11");

    var match = StatementRowMatcher.Match(InvestmentType.Fii, "Fundo Exemplo Renda", "abcd11", "Nubank", [fund]);

    Assert.Same(fund, match);
  }

  [Fact]
  public void Falls_back_to_type_and_name_ignoring_case()
  {
    var box = Candidate(InvestmentType.Caixinha, "Reserva");

    Assert.Same(box, StatementRowMatcher.Match(InvestmentType.Caixinha, "RESERVA", null, "nubank", [box]));
    Assert.Null(StatementRowMatcher.Match(InvestmentType.Other, "Reserva", null, "Nubank", [box]));
  }

  [Fact]
  public void Never_matches_deleted_investments()
  {
    var fund = Candidate(InvestmentType.Fii, "Fundo Exemplo Renda", "ABCD11");
    fund.Delete(Now);

    Assert.Null(StatementRowMatcher.Match(InvestmentType.Fii, "Fundo Exemplo Renda", "ABCD11", "Nubank", [fund]));
  }

  [Fact]
  public void Never_matches_a_holding_at_another_institution()
  {
    var atOtherBroker = Candidate(InvestmentType.Stock, "Empresa Exemplo", "EXMP3", "Other Broker");
    var bondElsewhere = Candidate(InvestmentType.TesouroDireto, "Tesouro IPCA+ 2029", null, "Other Broker");
    var atNubank = Candidate(InvestmentType.Stock, "Empresa Exemplo", "EXMP3");

    Assert.Null(StatementRowMatcher.Match(
      InvestmentType.Stock, "Empresa Exemplo", "EXMP3", "Nubank", [atOtherBroker]));
    Assert.Null(StatementRowMatcher.Match(
      InvestmentType.TesouroDireto, "Tesouro IPCA+ 2029", null, "Nubank", [bondElsewhere]));
    Assert.Same(atNubank, StatementRowMatcher.Match(
      InvestmentType.Stock, "Empresa Exemplo", "EXMP3", "Nubank", [atOtherBroker, atNubank]));
  }
}
