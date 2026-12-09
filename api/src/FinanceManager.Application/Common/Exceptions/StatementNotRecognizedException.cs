namespace FinanceManager.Application.Common.Exceptions;

public sealed class StatementNotRecognizedException(Exception? innerException = null)
  : Exception("Statement layout not recognised.", innerException);
