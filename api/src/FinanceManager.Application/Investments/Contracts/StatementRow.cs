using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.Contracts;

public sealed record StatementRow(
  InvestmentType Type,
  string Name,
  string? Ticker,
  string Institution,
  DateTime? MaturityDate,
  int LiquidityDays,
  PositionValues Position
);
