using FinanceManager.Application.Transactions.Contracts;

namespace FinanceManager.Application.Abstractions.Persistence;

public interface IReferenceDataReader
{
  Task<bool> IsActivePersonAsync(Guid id, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<CategoryData>> GetActiveCategoriesAsync(
    IReadOnlyCollection<Guid> ids,
    CancellationToken cancellationToken = default
  );
}
