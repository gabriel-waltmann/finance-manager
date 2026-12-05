namespace FinanceManager.Application.Transactions.Contracts;

public sealed record TransactionPersonData(
  Guid Id,
  Guid PersonId,
  Guid TransactionId,
  DateTime CreatedAt,
  DateTime? UpdatedAt,
  DateTime? DeletedAt
);
