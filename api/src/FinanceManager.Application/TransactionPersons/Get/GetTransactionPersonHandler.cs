using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Contracts;

namespace FinanceManager.Application.TransactionPersons.Get;

public sealed class GetTransactionPersonHandler(ITransactionAssignmentRepository repository)
{
  public async Task<TransactionPersonData> ExecuteAsync(
    Guid id,
    CancellationToken cancellationToken = default
  )
  {
    var assignment = await repository.GetPersonAssignmentAsync(id, false, cancellationToken)
      ?? throw new TransactionPersonNotFoundException();

    return TransactionContractMapper.ToData(assignment);
  }
}
