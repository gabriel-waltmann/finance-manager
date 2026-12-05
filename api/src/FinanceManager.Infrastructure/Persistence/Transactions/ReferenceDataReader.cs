using api.Models.Database;
using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Transactions.Contracts;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Infrastructure.Persistence.Transactions;

public sealed class ReferenceDataReader(DatabaseContext context) : IReferenceDataReader
{
  public Task<bool> IsActivePersonAsync(
    Guid id,
    CancellationToken cancellationToken = default
  ) => context.Persons.AnyAsync(
    item => item.Id == id && item.Deleted_at == null,
    cancellationToken
  );

  public async Task<IReadOnlyList<CategoryData>> GetActiveCategoriesAsync(
    IReadOnlyCollection<Guid> ids,
    CancellationToken cancellationToken = default
  ) => await context.Categories
    .AsNoTracking()
    .Where(item => ids.Contains(item.Id) && item.Deleted_at == null)
    .Select(item => new CategoryData(
      item.Id,
      item.Title,
      item.Description,
      item.Created_at,
      item.Updated_at,
      item.Deleted_at
    ))
    .ToListAsync(cancellationToken);
}
