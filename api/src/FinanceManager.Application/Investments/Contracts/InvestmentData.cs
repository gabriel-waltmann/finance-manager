using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.Contracts;

public sealed record InvestmentData(
  Guid Id,
  InvestmentType Type,
  string Name,
  string? Ticker,
  string Institution,
  DateTime? MaturityDate,
  int LiquidityDays,
  DateTime CreatedAt,
  DateTime? UpdatedAt,
  DateTime? DeletedAt
);
