using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Contracts;

namespace FinanceManager.Application.Transactions.Get;

public sealed class GetTransactionHandler(ITransactionReadRepository repository)
{
  public async Task<TransactionDetails> ExecuteAsync(
    Guid id,
    CancellationToken cancellationToken = default
  ) => await repository.GetDetailsAsync(id, cancellationToken)
    ?? throw new TransactionNotFoundException();
}
