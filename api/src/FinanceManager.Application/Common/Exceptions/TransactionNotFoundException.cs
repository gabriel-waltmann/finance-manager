namespace FinanceManager.Application.Common.Exceptions;

public sealed class TransactionNotFoundException()
  : Exception("Transaction not found.");
