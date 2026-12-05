using FinanceManager.Application.Abstractions.Persistence;

namespace FinanceManager.Application.TransactionPersons.Delete;

public sealed class DeleteTransactionPersonHandler(
  ITransactionAssignmentRepository repository,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
  {
    var assignment = await repository.GetPersonAssignmentAsync(id, false, cancellationToken);
    if (assignment is null)
    {
      return;
    }

    assignment.Delete(timeProvider.GetUtcNow().UtcDateTime);
    repository.Update(assignment);
    await unitOfWork.SaveChangesAsync(cancellationToken);
  }
}
