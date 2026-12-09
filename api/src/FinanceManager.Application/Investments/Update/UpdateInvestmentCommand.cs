using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.Update;

public sealed record UpdateInvestmentCommand(
  Guid Id,
  InvestmentType Type,
  string Name,
  string? Ticker,
  string Institution,
  DateTime? MaturityDate,
  int LiquidityDays
);
