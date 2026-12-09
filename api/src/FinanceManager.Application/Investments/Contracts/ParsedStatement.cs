namespace FinanceManager.Application.Investments.Contracts;

public sealed record ParsedStatement(DateTime Date, IReadOnlyList<StatementRow> Rows);
