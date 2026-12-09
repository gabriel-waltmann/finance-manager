using FinanceManager.Application.Investments.Statements;
using FinanceManager.Domain.Investments;

namespace FinanceManager.Tests.Application;

public sealed class StatementRowMatcherTests
{
  private static readonly DateTime Now = new(2026, 12, 9);

  private static Investment Candidate(InvestmentType type, string name, string? ticker = null) =>
    Investment.Create(Guid.NewGuid(), type, name, ticker, "Nubank", null, 0, Now);

  [Fact]
  public void Matches_by_ticker_ignoring_case()
  {
    var fund = Candidate(InvestmentType.Fii, "Old fund name", "ABCD11");

    var match = StatementRowMatcher.Match(InvestmentType.Fii, "Fundo Exemplo Renda", "abcd11", [fund]);

    Assert.Same(fund, match);
  }

  [Fact]
  public void Falls_back_to_type_and_name_ignoring_case()
  {
    var box = Candidate(InvestmentType.Caixinha, "Reserva");

    Assert.Same(box, StatementRowMatcher.Match(InvestmentType.Caixinha, "RESERVA", null, [box]));
    Assert.Null(StatementRowMatcher.Match(InvestmentType.Other, "Reserva", null, [box]));
  }

  [Fact]
  public void Never_matches_deleted_investments()
  {
    var fund = Candidate(InvestmentType.Fii, "Fundo Exemplo Renda", "ABCD11");
    fund.Delete(Now);

    Assert.Null(StatementRowMatcher.Match(InvestmentType.Fii, "Fundo Exemplo Renda", "ABCD11", [fund]));
  }
}
