using FinanceManager.Application.Transactions.Contracts;

namespace FinanceManager.Application.TransactionCategories.Set;

public sealed record SetTransactionCategoriesResult(
  IReadOnlyList<TransactionCategoryData> TransactionCategories,
  IReadOnlyList<CategoryData> Categories
);
