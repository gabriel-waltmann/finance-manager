using FinanceManager.Application.Transactions.Contracts;

namespace FinanceManager.Application.Transactions.AutoAssign;

public sealed record AutoAssignTransactionsCommand(
  TransactionFilter Filter,
  PersonAssignmentAction PersonAction,
  Guid? TargetPersonId,
  CategoryAssignmentAction CategoryAction,
  IReadOnlyCollection<Guid> TargetCategoryIds
);
