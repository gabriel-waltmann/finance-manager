namespace FinanceManager.Application.Transactions.Contracts;

public sealed record PagedTransactions(
  IReadOnlyList<TransactionDetails> Transactions,
  int Page,
  int Limit,
  int Total,
  int TotalPages
);
