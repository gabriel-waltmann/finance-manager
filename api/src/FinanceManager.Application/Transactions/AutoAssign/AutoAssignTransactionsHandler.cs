using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Contracts;
using FinanceManager.Domain.Transactions;

namespace FinanceManager.Application.Transactions.AutoAssign;

public sealed class AutoAssignTransactionsHandler(
  ITransactionReadRepository transactionReadRepository,
  ITransactionAssignmentRepository assignmentRepository,
  IReferenceDataReader referenceDataReader,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task<AutoAssignTransactionsResult> ExecuteAsync(
    AutoAssignTransactionsCommand command,
    CancellationToken cancellationToken = default
  )
  {
    var transactionIds = await transactionReadRepository.FindIdsAsync(
      command.Filter,
      cancellationToken
    );

    await ValidateTargetsAsync(command, cancellationToken);

    if (transactionIds.Count == 0)
    {
      return new AutoAssignTransactionsResult(0, 0, 0);
    }

    var personAssignments = await assignmentRepository.GetActivePersonAssignmentsAsync(
      transactionIds,
      cancellationToken
    );
    var personByTransactionId = personAssignments.ToDictionary(item => item.TransactionId);
    var categoryAssignments = await assignmentRepository.GetActiveCategoryAssignmentsAsync(
      transactionIds,
      cancellationToken
    );
    var categoryByTransactionId = categoryAssignments
      .GroupBy(item => item.TransactionId)
      .ToDictionary(group => group.Key, group => group.ToList());
    var visibleCategories = await referenceDataReader.GetActiveCategoriesAsync(
      categoryAssignments.Select(item => item.CategoryId).Distinct().ToList(),
      cancellationToken
    );
    var visibleCategoryIds = visibleCategories.Select(item => item.Id).ToHashSet();
    var targetCategoryIds = command.TargetCategoryIds.ToHashSet();
    var now = timeProvider.GetUtcNow().UtcDateTime;
    var personChangedCount = 0;
    var categoryChangedCount = 0;

    foreach (var transactionId in transactionIds)
    {
      if (ApplyPersonAssignment(
        transactionId,
        personByTransactionId.GetValueOrDefault(transactionId),
        command,
        now
      ))
      {
        personChangedCount++;
      }

      if (ApplyCategoryAssignments(
        transactionId,
        categoryByTransactionId.GetValueOrDefault(transactionId, []),
        visibleCategoryIds,
        targetCategoryIds,
        command.CategoryAction,
        now
      ))
      {
        categoryChangedCount++;
      }
    }

    await unitOfWork.SaveChangesAsync(cancellationToken);

    return new AutoAssignTransactionsResult(
      transactionIds.Count,
      personChangedCount,
      categoryChangedCount
    );
  }

  private async Task ValidateTargetsAsync(
    AutoAssignTransactionsCommand command,
    CancellationToken cancellationToken
  )
  {
    if (command.PersonAction == PersonAssignmentAction.Set &&
        (!command.TargetPersonId.HasValue ||
         !await referenceDataReader.IsActivePersonAsync(
           command.TargetPersonId.Value,
           cancellationToken
         )))
    {
      throw new PersonNotFoundException();
    }

    if (command.CategoryAction is CategoryAssignmentAction.Add or CategoryAssignmentAction.Replace)
    {
      var requestedIds = command.TargetCategoryIds.ToHashSet();
      var categories = await referenceDataReader.GetActiveCategoriesAsync(
        requestedIds,
        cancellationToken
      );
      if (categories.Count != requestedIds.Count)
      {
        throw new CategoryNotFoundException();
      }
    }
  }

  private bool ApplyPersonAssignment(
    Guid transactionId,
    TransactionPersonAssignment? current,
    AutoAssignTransactionsCommand command,
    DateTime now
  )
  {
    if (command.PersonAction == PersonAssignmentAction.Unchanged)
    {
      return false;
    }

    if (command.PersonAction == PersonAssignmentAction.Clear)
    {
      if (current is null || !current.Delete(now))
      {
        return false;
      }

      assignmentRepository.Update(current);
      return true;
    }

    var targetPersonId = command.TargetPersonId!.Value;
    if (current is null)
    {
      assignmentRepository.Add(TransactionPersonAssignment.Create(
        Guid.NewGuid(),
        targetPersonId,
        transactionId,
        now
      ));
      return true;
    }

    if (!current.Reassign(targetPersonId, transactionId, now))
    {
      return false;
    }

    assignmentRepository.Update(current);
    return true;
  }

  private bool ApplyCategoryAssignments(
    Guid transactionId,
    IReadOnlyCollection<TransactionCategoryAssignment> current,
    HashSet<Guid> visibleCategoryIds,
    HashSet<Guid> targetCategoryIds,
    CategoryAssignmentAction action,
    DateTime now
  )
  {
    if (action == CategoryAssignmentAction.Unchanged)
    {
      return false;
    }

    var currentCategoryIds = current.Select(item => item.CategoryId).ToHashSet();
    var toRemove = action is CategoryAssignmentAction.Replace or CategoryAssignmentAction.Clear
      ? current.Where(item =>
        visibleCategoryIds.Contains(item.CategoryId) &&
        !targetCategoryIds.Contains(item.CategoryId)
      ).ToList()
      : [];
    var toAdd = action is CategoryAssignmentAction.Add or CategoryAssignmentAction.Replace
      ? targetCategoryIds.Where(id => !currentCategoryIds.Contains(id)).ToList()
      : [];

    if (toRemove.Count == 0 && toAdd.Count == 0)
    {
      return false;
    }

    foreach (var assignment in toRemove)
    {
      assignment.Delete(now);
      assignmentRepository.Update(assignment);
    }

    foreach (var categoryId in toAdd)
    {
      assignmentRepository.Add(TransactionCategoryAssignment.Create(
        Guid.NewGuid(),
        transactionId,
        categoryId,
        now
      ));
    }

    return true;
  }
}
