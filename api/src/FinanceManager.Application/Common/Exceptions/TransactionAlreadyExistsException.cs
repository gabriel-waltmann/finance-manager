namespace FinanceManager.Application.Common.Exceptions;

public sealed class TransactionAlreadyExistsException()
  : Exception("Transaction already exists.");
