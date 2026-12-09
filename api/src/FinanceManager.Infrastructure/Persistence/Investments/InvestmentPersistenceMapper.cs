using api.Models.Investment;
using api.Models.InvestmentPosition;
using FinanceManager.Domain.Investments;

namespace FinanceManager.Infrastructure.Persistence.Investments;

internal static class InvestmentPersistenceMapper
{
  public static Investment ToDomain(InvestmentModel model) => Investment.Restore(
    model.Id,
    model.Type,
    model.Name,
    model.Ticker,
    model.Institution,
    model.Maturity_date,
    model.Liquidity_days,
    model.Created_at,
    model.Updated_at,
    model.Deleted_at
  );

  public static InvestmentModel ToModel(Investment investment) => new()
  {
    Id = investment.Id,
    Type = investment.Type,
    Name = investment.Name,
    Ticker = investment.Ticker,
    Institution = investment.Institution,
    Maturity_date = investment.MaturityDate,
    Liquidity_days = investment.LiquidityDays,
    Created_at = investment.CreatedAt,
    Updated_at = investment.UpdatedAt,
    Deleted_at = investment.DeletedAt
  };

  public static InvestmentPosition ToDomain(InvestmentPositionModel model) => InvestmentPosition.Restore(
    model.Id,
    model.InvestmentId,
    model.Date,
    model.Quantity,
    model.Invested_amount,
    model.Gross_balance,
    model.Income_tax,
    model.Iof,
    model.Fees,
    model.FileId,
    model.Created_at,
    model.Updated_at
  );

  public static InvestmentPositionModel ToModel(InvestmentPosition position) => new()
  {
    Id = position.Id,
    InvestmentId = position.InvestmentId,
    Date = position.Date,
    Quantity = position.Quantity,
    Invested_amount = position.InvestedAmount,
    Gross_balance = position.GrossBalance,
    Income_tax = position.IncomeTax,
    Iof = position.Iof,
    Fees = position.Fees,
    FileId = position.FileId,
    Created_at = position.CreatedAt,
    Updated_at = position.UpdatedAt
  };
}
