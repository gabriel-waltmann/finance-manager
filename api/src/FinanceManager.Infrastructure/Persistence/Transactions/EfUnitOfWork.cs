using api.Models.Database;
using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Infrastructure.Persistence.Transactions;

public sealed class EfUnitOfWork(DatabaseContext context) : IUnitOfWork
{
  public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
  {
    try
    {
      await context.SaveChangesAsync(cancellationToken);
    }
    catch (DbUpdateException exception)
    {
      throw new PersistenceConflictException(exception);
    }
  }
}
