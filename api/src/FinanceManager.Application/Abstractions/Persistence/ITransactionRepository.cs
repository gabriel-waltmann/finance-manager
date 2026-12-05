using FinanceManager.Domain.Transactions;

namespace FinanceManager.Application.Abstractions.Persistence;

public interface ITransactionRepository
{
  Task<bool> ExistsActiveDuplicateAsync(
    DateTime date,
    string title,
    decimal amount,
    CancellationToken cancellationToken = default
  );

  Task<Transaction?> GetAsync(
    Guid id,
    bool includeDeleted,
    CancellationToken cancellationToken = default
  );

  void Add(Transaction transaction);
  void Update(Transaction transaction);
}
