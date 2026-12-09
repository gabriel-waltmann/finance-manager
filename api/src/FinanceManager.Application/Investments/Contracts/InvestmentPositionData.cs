namespace FinanceManager.Application.Investments.Contracts;

public sealed record InvestmentPositionData(
  Guid Id,
  Guid InvestmentId,
  DateTime Date,
  decimal? Quantity,
  decimal? InvestedAmount,
  decimal GrossBalance,
  decimal IncomeTax,
  decimal Iof,
  decimal Fees,
  decimal NetBalance,
  Guid? FileId,
  DateTime CreatedAt,
  DateTime? UpdatedAt
);
