namespace FinanceManager.Application.Transactions.Contracts;

public sealed record TransactionCategoryData(
  Guid Id,
  Guid TransactionId,
  Guid CategoryId,
  DateTime CreatedAt,
  DateTime? UpdatedAt,
  DateTime? DeletedAt
);
