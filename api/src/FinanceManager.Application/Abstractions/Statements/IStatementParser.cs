using FinanceManager.Application.Investments.Contracts;

namespace FinanceManager.Application.Abstractions.Statements;

public interface IStatementParser
{
  // Throws StatementNotRecognizedException for unreadable input, an unknown layout,
  // or rows that do not add up to the statement's own totals.
  ParsedStatement Parse(byte[] content);
}
