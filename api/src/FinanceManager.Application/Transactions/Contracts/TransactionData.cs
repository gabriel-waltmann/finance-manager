namespace FinanceManager.Application.Transactions.Contracts;

public sealed record TransactionData(
  Guid Id,
  DateTime Date,
  string Title,
  decimal Amount,
  DateTime CreatedAt,
  DateTime? UpdatedAt,
  DateTime? DeletedAt
);
