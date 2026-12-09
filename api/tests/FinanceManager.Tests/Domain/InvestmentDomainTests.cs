using FinanceManager.Domain.Investments;

namespace FinanceManager.Tests.Domain;

public sealed class InvestmentDomainTests
{
  private static readonly DateTime Now = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

  private static InvestmentPosition CreatePosition(
    decimal grossBalance = 100.00m,
    decimal incomeTax = 2.50m,
    decimal iof = 0m,
    decimal fees = 0.20m,
    DateTime? date = null,
    Guid? fileId = null
  ) => InvestmentPosition.Create(
    Guid.NewGuid(),
    Guid.NewGuid(),
    date ?? new DateTime(2026, 12, 8),
    0.02m,
    90m,
    grossBalance,
    incomeTax,
    iof,
    fees,
    fileId,
    Now
  );

  private static Investment CreateInvestment(string? ticker) => Investment.Create(
    Guid.NewGuid(),
    InvestmentType.Fii,
    "Fund",
    ticker,
    "Nubank",
    null,
    2,
    Now
  );

  [Fact]
  public void Net_balance_is_gross_minus_taxes_and_fees()
  {
    var position = CreatePosition(100.00m, 2.50m, 0m, 0.20m);

    Assert.Equal(97.30m, position.NetBalance);
  }

  [Fact]
  public void Position_date_is_truncated_to_the_day()
  {
    var position = CreatePosition(date: new DateTime(2026, 12, 8, 15, 30, 0));

    Assert.Equal(new DateTime(2026, 12, 8), position.Date);
  }

  [Fact]
  public void Replace_overwrites_values_and_file_but_keeps_identity()
  {
    var fileId = Guid.NewGuid();
    var position = CreatePosition(fileId: fileId);
    var (id, investmentId, date, createdAt) =
      (position.Id, position.InvestmentId, position.Date, position.CreatedAt);
    var t1 = Now.AddHours(1);

    position.Replace(1m, null, 50m, 1m, 0m, 0m, null, t1);

    Assert.Equal(id, position.Id);
    Assert.Equal(investmentId, position.InvestmentId);
    Assert.Equal(date, position.Date);
    Assert.Equal(createdAt, position.CreatedAt);
    Assert.Equal(1m, position.Quantity);
    Assert.Null(position.InvestedAmount);
    Assert.Equal(50m, position.GrossBalance);
    Assert.Null(position.FileId);
    Assert.Equal(t1, position.UpdatedAt);
  }

  [Fact]
  public void Negative_amounts_are_rejected()
  {
    Assert.Throws<ArgumentOutOfRangeException>(() => CreatePosition(grossBalance: -1m));

    var position = CreatePosition();
    Assert.Throws<ArgumentOutOfRangeException>(
      () => position.Replace(null, null, 1m, 0m, 0m, -0.01m, null, Now)
    );
  }

  [Fact]
  public void Delete_is_idempotent_and_keeps_first_timestamp()
  {
    var investment = CreateInvestment(null);
    var t1 = Now.AddHours(1);
    var t2 = Now.AddHours(2);

    investment.Delete(t1);
    investment.Delete(t2);

    Assert.Equal(t1, investment.DeletedAt);
    Assert.True(investment.IsDeleted);
  }

  [Fact]
  public void Ticker_is_uppercased_and_blank_becomes_null()
  {
    Assert.Equal("ABCD11", CreateInvestment("abcd11").Ticker);
    Assert.Null(CreateInvestment("  ").Ticker);

    var investment = CreateInvestment(null);
    investment.Update(InvestmentType.Fii, "Fund", "abcd11", "Nubank", null, 2, Now);
    Assert.Equal("ABCD11", investment.Ticker);
    investment.Update(InvestmentType.Fii, "Fund", "  ", "Nubank", null, 2, Now);
    Assert.Null(investment.Ticker);
  }
}
