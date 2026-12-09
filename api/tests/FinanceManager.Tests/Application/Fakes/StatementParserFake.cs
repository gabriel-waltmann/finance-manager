using FinanceManager.Application.Abstractions.Statements;
using FinanceManager.Application.Investments.Contracts;

namespace FinanceManager.Tests.Application.Fakes;

public sealed class StatementParserFake : IStatementParser
{
  public ParsedStatement? Result { get; init; }
  public Exception? Failure { get; init; }

  public ParsedStatement Parse(byte[] content) =>
    Failure is not null ? throw Failure : Result!;
}
