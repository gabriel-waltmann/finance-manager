namespace FinanceManager.Application.Transactions.Contracts;

public sealed record TransactionFilter(
  string? Title,
  DateTime? StartDate,
  DateTime? EndDate,
  Guid? PersonId,
  bool Unassigned,
  IReadOnlyCollection<Guid> CategoryIds,
  bool Uncategorized,
  bool WithDeleted = false
);
