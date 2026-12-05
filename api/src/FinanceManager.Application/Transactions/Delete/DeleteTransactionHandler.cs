using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;

namespace FinanceManager.Application.Transactions.Delete;

public sealed class DeleteTransactionHandler(
  ITransactionRepository repository,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
  {
    var transaction = await repository.GetAsync(id, true, cancellationToken)
      ?? throw new TransactionNotFoundException();

    transaction.Delete(timeProvider.GetUtcNow().UtcDateTime);
    repository.Update(transaction);
    await unitOfWork.SaveChangesAsync(cancellationToken);
  }
}
