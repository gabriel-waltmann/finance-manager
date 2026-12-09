namespace FinanceManager.Application.Investments.Contracts;

public sealed record PositionValues(
  decimal? Quantity,
  decimal? InvestedAmount,
  decimal GrossBalance,
  decimal IncomeTax,
  decimal Iof,
  decimal Fees
);
