using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Contracts;
using FinanceManager.Domain.Transactions;

namespace FinanceManager.Application.TransactionPersons.Create;

public sealed class CreateTransactionPersonHandler(
  ITransactionRepository transactionRepository,
  ITransactionAssignmentRepository assignmentRepository,
  IReferenceDataReader referenceDataReader,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task<TransactionPersonData> ExecuteAsync(
    CreateTransactionPersonCommand command,
    CancellationToken cancellationToken = default
  )
  {
    if (!await referenceDataReader.IsActivePersonAsync(command.PersonId, cancellationToken))
    {
      throw new PersonNotFoundException();
    }

    if (await transactionRepository.GetAsync(command.TransactionId, false, cancellationToken) is null)
    {
      throw new TransactionNotFoundException();
    }

    if (await assignmentRepository.HasActivePersonAssignmentAsync(
      command.TransactionId,
      null,
      cancellationToken
    ))
    {
      throw new TransactionPersonAlreadyExistsException();
    }

    var assignment = TransactionPersonAssignment.Create(
      Guid.NewGuid(),
      command.PersonId,
      command.TransactionId,
      timeProvider.GetUtcNow().UtcDateTime
    );
    assignmentRepository.Add(assignment);
    await unitOfWork.SaveChangesAsync(cancellationToken);

    return TransactionContractMapper.ToData(assignment);
  }
}
