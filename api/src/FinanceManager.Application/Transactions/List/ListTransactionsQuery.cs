using FinanceManager.Application.Transactions.Contracts;

namespace FinanceManager.Application.Transactions.List;

public sealed record ListTransactionsQuery(
  string? Search,
  TransactionFilter Filter,
  int Page,
  int Limit,
  string Order
);
