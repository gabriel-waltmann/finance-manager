using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Abstractions.Statements;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Application.Investments.Statements;

namespace FinanceManager.Application.Investments.PreviewStatement;

public sealed class PreviewStatementHandler(
  IStatementParser parser,
  IFileStore fileStore,
  IInvestmentRepository repository,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task<StatementPreviewData> ExecuteAsync(
    PreviewStatementCommand command,
    CancellationToken cancellationToken = default
  )
  {
    // Parsing runs first so that a rejected statement is never stored.
    var statement = parser.Parse(command.Content);

    var fileId = Guid.NewGuid();
    fileStore.AddCustodyStatement(
      fileId,
      command.FileName,
      command.Content,
      timeProvider.GetUtcNow().UtcDateTime
    );
    await unitOfWork.SaveChangesAsync(cancellationToken);

    var investments = await repository.ListActiveAsync(cancellationToken);
    var rows = statement.Rows
      .Select(row => new StatementPreviewRow(
        StatementRowMatcher.Match(row.Type, row.Name, row.Ticker, row.Institution, investments)?.Id,
        row
      ))
      .ToList();

    return new StatementPreviewData(fileId, statement.Date, rows);
  }
}
