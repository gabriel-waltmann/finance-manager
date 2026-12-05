using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Contracts;

namespace FinanceManager.Application.TransactionPersons.Update;

public sealed class UpdateTransactionPersonHandler(
  ITransactionRepository transactionRepository,
  ITransactionAssignmentRepository assignmentRepository,
  IReferenceDataReader referenceDataReader,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task ExecuteAsync(
    UpdateTransactionPersonCommand command,
    CancellationToken cancellationToken = default
  )
  {
    var assignment = await assignmentRepository.GetPersonAssignmentAsync(
      command.Id,
      false,
      cancellationToken
    ) ?? throw new TransactionPersonNotFoundException();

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
      command.Id,
      cancellationToken
    ))
    {
      throw new TransactionPersonAlreadyExistsException();
    }

    assignment.Reassign(
      command.PersonId,
      command.TransactionId,
      timeProvider.GetUtcNow().UtcDateTime
    );
    assignmentRepository.Update(assignment);
    await unitOfWork.SaveChangesAsync(cancellationToken);
  }
}
