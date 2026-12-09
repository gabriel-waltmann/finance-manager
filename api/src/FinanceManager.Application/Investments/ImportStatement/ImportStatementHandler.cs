using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Application.Investments.Statements;
using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.ImportStatement;

public sealed class ImportStatementHandler(
  IFileStore fileStore,
  IInvestmentRepository repository,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task ExecuteAsync(
    ImportStatementCommand command,
    CancellationToken cancellationToken = default
  )
  {
    if (!await fileStore.ExistsAsync(command.FileId, cancellationToken))
    {
      throw new StatementFileNotFoundException();
    }

    var now = timeProvider.GetUtcNow().UtcDateTime;
    var candidates = (await repository.ListActiveAsync(cancellationToken)).ToList();
    var written = new HashSet<Guid>();

    foreach (var row in command.Rows)
    {
      var investment = row.MatchedInvestmentId is { } matchedId
        ? candidates.FirstOrDefault(candidate => candidate.Id == matchedId)
          ?? throw new InvestmentNotFoundException()
        // Matching again protects against a stale preview creating a duplicate.
        : StatementRowMatcher.Match(row.Type, row.Name, row.Ticker, row.Institution, candidates)
          ?? Create(row, now, candidates);

      // A second row for the same investment would add a second balance for the
      // same day, which the unique index rejects only at save time.
      if (!written.Add(investment.Id))
      {
        throw new DuplicateStatementRowException();
      }

      await InvestmentPositionWriter.WriteAsync(
        repository,
        investment.Id,
        new PositionEntry(command.Date, row.Position),
        command.FileId,
        now,
        cancellationToken
      );
    }

    await unitOfWork.SaveChangesAsync(cancellationToken);
  }

  private Investment Create(ImportStatementRow row, DateTime now, List<Investment> candidates)
  {
    var investment = Investment.Create(
      Guid.NewGuid(),
      row.Type,
      row.Name,
      row.Ticker,
      row.Institution,
      row.MaturityDate,
      row.LiquidityDays,
      now
    );
    repository.Add(investment);
    candidates.Add(investment);
    return investment;
  }
}
