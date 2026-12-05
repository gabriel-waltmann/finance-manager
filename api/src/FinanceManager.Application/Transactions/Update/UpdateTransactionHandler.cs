using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;

namespace FinanceManager.Application.Transactions.Update;

public sealed class UpdateTransactionHandler(
  ITransactionRepository repository,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task ExecuteAsync(
    UpdateTransactionCommand command,
    CancellationToken cancellationToken = default
  )
  {
    var transaction = await repository.GetAsync(command.Id, true, cancellationToken)
      ?? throw new TransactionNotFoundException();

    transaction.Update(
      command.Date,
      command.Title,
      command.Amount,
      timeProvider.GetUtcNow().UtcDateTime
    );
    repository.Update(transaction);
    await unitOfWork.SaveChangesAsync(cancellationToken);
  }
}
