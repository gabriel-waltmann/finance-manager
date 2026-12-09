namespace FinanceManager.Application.Investments.Contracts;

public sealed record StatementPreviewData(
  Guid FileId,
  DateTime Date,
  IReadOnlyList<StatementPreviewRow> Rows
);
