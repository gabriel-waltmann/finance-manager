using FinanceManager.Application.Investments.Contracts;

namespace FinanceManager.Application.Investments.RecordPosition;

public sealed record RecordInvestmentPositionCommand(Guid InvestmentId, PositionEntry Entry);
