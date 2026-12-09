using api.Models.Database;
using api.Models.File;
using api.Models.FileCategory;
using FinanceManager.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Infrastructure.Persistence.Files;

public sealed class FileStore(DatabaseContext context) : IFileStore
{
  public void AddCustodyStatement(Guid id, string fileName, byte[] content, DateTime createdAt) =>
    context.Files.Add(new FileModel
    {
      Id = id,
      Name = fileName,
      Data = content,
      Category = FileCategoryName.NubankCustody,
      Created_at = createdAt
    });

  public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
    context.Files.AnyAsync(file =>
      file.Id == id &&
      file.Category == FileCategoryName.NubankCustody &&
      file.Deleted_at == null,
      cancellationToken
    );
}
