namespace FinanceManager.Application.TransactionCategories.Set;

public sealed record SetTransactionCategoriesCommand(
  Guid TransactionId,
  IReadOnlyCollection<Guid> CategoryIds
);
