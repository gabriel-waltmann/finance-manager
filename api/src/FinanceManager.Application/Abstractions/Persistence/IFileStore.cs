namespace FinanceManager.Application.Abstractions.Persistence;

public interface IFileStore
{
  // Stages an uploaded custody statement; it is written by the next IUnitOfWork save.
  void AddCustodyStatement(Guid id, string fileName, byte[] content, DateTime createdAt);

  Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
