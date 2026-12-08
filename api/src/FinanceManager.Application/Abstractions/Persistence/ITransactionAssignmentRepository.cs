using FinanceManager.Domain.Transactions;

namespace FinanceManager.Application.Abstractions.Persistence;

public interface ITransactionAssignmentRepository
{
  Task<TransactionPersonAssignment?> GetPersonAssignmentAsync(
    Guid id,
    bool includeDeleted,
    CancellationToken cancellationToken = default
  );

  Task<IReadOnlyList<TransactionPersonAssignment>> ListPersonAssignmentsAsync(
    bool includeDeleted,
    CancellationToken cancellationToken = default
  );

  Task<bool> HasActivePersonAssignmentAsync(
    Guid transactionId,
    Guid? excludingId = null,
    CancellationToken cancellationToken = default
  );

  Task<IReadOnlyList<TransactionPersonAssignment>> GetActivePersonAssignmentsAsync(
    IReadOnlyCollection<Guid> transactionIds,
    CancellationToken cancellationToken = default
  );

  Task<IReadOnlyList<TransactionCategoryAssignment>> GetActiveCategoryAssignmentsAsync(
    IReadOnlyCollection<Guid> transactionIds,
    CancellationToken cancellationToken = default
  );

  void Add(TransactionPersonAssignment assignment);
  void Update(TransactionPersonAssignment assignment);
  void Add(TransactionCategoryAssignment assignment);
  void Update(TransactionCategoryAssignment assignment);
}
