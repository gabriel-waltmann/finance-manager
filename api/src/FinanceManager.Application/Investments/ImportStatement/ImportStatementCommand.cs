namespace FinanceManager.Application.Investments.ImportStatement;

public sealed record ImportStatementCommand(
  Guid FileId,
  DateTime Date,
  IReadOnlyList<ImportStatementRow> Rows
);
