namespace FinanceManager.Application.Transactions.Contracts;

public sealed record TransactionDetails(
  TransactionData Transaction,
  TransactionPersonData? TransactionPerson,
  PersonData? Person,
  IReadOnlyList<TransactionCategoryData> TransactionCategories,
  IReadOnlyList<CategoryData> Categories
);
