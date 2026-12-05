using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Transactions.Contracts;

namespace FinanceManager.Application.TransactionPersons.List;

public sealed class ListTransactionPersonsHandler(ITransactionAssignmentRepository repository)
{
  public async Task<IReadOnlyList<TransactionPersonData>> ExecuteAsync(
    bool withDeleted,
    CancellationToken cancellationToken = default
  ) => (await repository.ListPersonAssignmentsAsync(withDeleted, cancellationToken))
    .Select(TransactionContractMapper.ToData)
    .ToList();
}
