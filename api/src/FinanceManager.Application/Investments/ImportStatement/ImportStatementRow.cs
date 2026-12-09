using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.ImportStatement;

public sealed record ImportStatementRow(
  Guid? MatchedInvestmentId,
  InvestmentType Type,
  string Name,
  string? Ticker,
  string Institution,
  DateTime? MaturityDate,
  int LiquidityDays,
  PositionValues Position
);
