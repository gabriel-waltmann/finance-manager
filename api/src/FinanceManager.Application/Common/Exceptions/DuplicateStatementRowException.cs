namespace FinanceManager.Application.Common.Exceptions;

public sealed class DuplicateStatementRowException()
  : Exception("Two statement rows refer to the same investment.");
