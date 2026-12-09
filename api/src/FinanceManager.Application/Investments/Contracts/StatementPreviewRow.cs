namespace FinanceManager.Application.Investments.Contracts;

public sealed record StatementPreviewRow(Guid? MatchedInvestmentId, StatementRow Row);
