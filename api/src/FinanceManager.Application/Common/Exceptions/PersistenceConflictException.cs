namespace FinanceManager.Application.Common.Exceptions;

public sealed class PersistenceConflictException(Exception innerException)
  : Exception("A persistence constraint was violated.", innerException);
