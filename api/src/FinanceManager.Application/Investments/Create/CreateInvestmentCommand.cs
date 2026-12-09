using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.Create;

public sealed record CreateInvestmentCommand(
  InvestmentType Type,
  string Name,
  string? Ticker,
  string Institution,
  DateTime? MaturityDate,
  int LiquidityDays,
  PositionEntry? Position
);
