using FinanceManager.Application.Abstractions.Persistence;

namespace FinanceManager.Tests.Application.Fakes;

public sealed class FileStoreFake : IFileStore
{
  public List<Guid> Added { get; } = [];
  public HashSet<Guid> Seeded { get; } = [];

  public void AddCustodyStatement(Guid id, string fileName, byte[] content, DateTime createdAt) =>
    Added.Add(id);

  public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
    Task.FromResult(Added.Contains(id) || Seeded.Contains(id));
}
