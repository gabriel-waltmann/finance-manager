using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Transactions.Contracts;

namespace FinanceManager.Application.Transactions.List;

public sealed class ListTransactionsHandler(ITransactionReadRepository repository)
{
  public Task<PagedTransactions> ExecuteAsync(
    ListTransactionsQuery query,
    CancellationToken cancellationToken = default
  ) => repository.ListAsync(query, cancellationToken);
}
