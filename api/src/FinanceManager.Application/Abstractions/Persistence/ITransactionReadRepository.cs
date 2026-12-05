using FinanceManager.Application.Transactions.Contracts;
using FinanceManager.Application.Transactions.List;

namespace FinanceManager.Application.Abstractions.Persistence;

public interface ITransactionReadRepository
{
  Task<TransactionDetails?> GetDetailsAsync(
    Guid id,
    CancellationToken cancellationToken = default
  );

  Task<PagedTransactions> ListAsync(
    ListTransactionsQuery query,
    CancellationToken cancellationToken = default
  );

  Task<IReadOnlyList<Guid>> FindIdsAsync(
    TransactionFilter filter,
    CancellationToken cancellationToken = default
  );
}
