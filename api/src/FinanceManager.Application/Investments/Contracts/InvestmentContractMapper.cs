using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.Contracts;

public static class InvestmentContractMapper
{
  public static InvestmentData ToData(Investment investment) => new(
    investment.Id,
    investment.Type,
    investment.Name,
    investment.Ticker,
    investment.Institution,
    investment.MaturityDate,
    investment.LiquidityDays,
    investment.CreatedAt,
    investment.UpdatedAt,
    investment.DeletedAt
  );

  public static InvestmentPositionData ToData(InvestmentPosition position) => new(
    position.Id,
    position.InvestmentId,
    position.Date,
    position.Quantity,
    position.InvestedAmount,
    position.GrossBalance,
    position.IncomeTax,
    position.Iof,
    position.Fees,
    position.NetBalance,
    position.FileId,
    position.CreatedAt,
    position.UpdatedAt
  );
}
