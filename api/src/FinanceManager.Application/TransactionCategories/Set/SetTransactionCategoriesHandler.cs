using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Contracts;
using FinanceManager.Domain.Transactions;

namespace FinanceManager.Application.TransactionCategories.Set;

public sealed class SetTransactionCategoriesHandler(
  ITransactionRepository transactionRepository,
  ITransactionAssignmentRepository assignmentRepository,
  IReferenceDataReader referenceDataReader,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task<SetTransactionCategoriesResult> ExecuteAsync(
    SetTransactionCategoriesCommand command,
    CancellationToken cancellationToken = default
  )
  {
    if (await transactionRepository.GetAsync(
      command.TransactionId,
      false,
      cancellationToken
    ) is null)
    {
      throw new TransactionNotFoundException();
    }

    var requestedIds = command.CategoryIds.ToHashSet();
    var requestedCategories = await referenceDataReader.GetActiveCategoriesAsync(
      requestedIds,
      cancellationToken
    );
    if (requestedCategories.Count != requestedIds.Count)
    {
      throw new CategoryNotFoundException();
    }

    var current = await assignmentRepository.GetActiveCategoryAssignmentsAsync(
      [command.TransactionId],
      cancellationToken
    );
    var currentCategoryIds = current.Select(item => item.CategoryId).ToHashSet();
    var visibleCurrent = await referenceDataReader.GetActiveCategoriesAsync(
      currentCategoryIds,
      cancellationToken
    );
    var visibleCurrentIds = visibleCurrent.Select(item => item.Id).ToHashSet();
    var now = timeProvider.GetUtcNow().UtcDateTime;

    foreach (var assignment in current.Where(item =>
      visibleCurrentIds.Contains(item.CategoryId) &&
      !requestedIds.Contains(item.CategoryId)
    ))
    {
      assignment.Delete(now);
      assignmentRepository.Update(assignment);
    }

    foreach (var categoryId in requestedIds.Where(id => !currentCategoryIds.Contains(id)))
    {
      assignmentRepository.Add(TransactionCategoryAssignment.Create(
        Guid.NewGuid(),
        command.TransactionId,
        categoryId,
        now
      ));
    }

    try
    {
      await unitOfWork.SaveChangesAsync(cancellationToken);
    }
    catch (PersistenceConflictException)
    {
      throw new TransactionCategoryAlreadyExistsException();
    }

    var savedAssignments = await assignmentRepository.GetActiveCategoryAssignmentsAsync(
      [command.TransactionId],
      cancellationToken
    );

    return new SetTransactionCategoriesResult(
      savedAssignments
        .OrderBy(item => item.CreatedAt)
        .ThenBy(item => item.Id)
        .Select(TransactionContractMapper.ToData)
        .ToList(),
      requestedCategories.OrderBy(item => item.Title).ToList()
    );
  }
}
