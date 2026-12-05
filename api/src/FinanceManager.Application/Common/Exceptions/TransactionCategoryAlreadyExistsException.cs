namespace FinanceManager.Application.Common.Exceptions;

public sealed class TransactionCategoryAlreadyExistsException()
  : Exception("Transaction category already exists.");
