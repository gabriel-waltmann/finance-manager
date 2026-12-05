using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Contracts;
using FinanceManager.Domain.Transactions;

namespace FinanceManager.Application.Transactions.Create;

public sealed class CreateTransactionHandler(
  ITransactionRepository repository,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task<TransactionData> ExecuteAsync(
    CreateTransactionCommand command,
    CancellationToken cancellationToken = default
  )
  {
    if (await repository.ExistsActiveDuplicateAsync(
      command.Date,
      command.Title,
      command.Amount,
      cancellationToken
    ))
    {
      throw new TransactionAlreadyExistsException();
    }

    var transaction = Transaction.Create(
      Guid.NewGuid(),
      command.Date,
      command.Title,
      command.Amount,
      timeProvider.GetUtcNow().UtcDateTime
    );

    repository.Add(transaction);
    await unitOfWork.SaveChangesAsync(cancellationToken);

    return TransactionContractMapper.ToData(transaction);
  }
}
