using FinanceManager.Application.Abstractions.Persistence;

namespace FinanceManager.Tests.Application.Fakes;

public sealed class CountingUnitOfWork : IUnitOfWork
{
  public int SaveCount { get; private set; }

  public Task SaveChangesAsync(CancellationToken cancellationToken = default)
  {
    SaveCount++;
    return Task.CompletedTask;
  }
}
