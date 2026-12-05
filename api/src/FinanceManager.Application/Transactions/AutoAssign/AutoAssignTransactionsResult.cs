namespace FinanceManager.Application.Transactions.AutoAssign;

public sealed record AutoAssignTransactionsResult(
  int MatchedCount,
  int PersonChangedCount,
  int CategoryChangedCount
);
