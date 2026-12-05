namespace FinanceManager.Domain.Transactions;

public sealed class TransactionCategoryAssignment
{
  private TransactionCategoryAssignment(
    Guid id,
    Guid transactionId,
    Guid categoryId,
    DateTime createdAt,
    DateTime? updatedAt,
    DateTime? deletedAt
  )
  {
    Id = id;
    TransactionId = transactionId;
    CategoryId = categoryId;
    CreatedAt = createdAt;
    UpdatedAt = updatedAt;
    DeletedAt = deletedAt;
  }

  public Guid Id { get; }
  public Guid TransactionId { get; }
  public Guid CategoryId { get; }
  public DateTime CreatedAt { get; }
  public DateTime? UpdatedAt { get; }
  public DateTime? DeletedAt { get; private set; }

  public static TransactionCategoryAssignment Create(
    Guid id,
    Guid transactionId,
    Guid categoryId,
    DateTime createdAt
  ) => new(id, transactionId, categoryId, createdAt, null, null);

  public static TransactionCategoryAssignment Restore(
    Guid id,
    Guid transactionId,
    Guid categoryId,
    DateTime createdAt,
    DateTime? updatedAt,
    DateTime? deletedAt
  ) => new(id, transactionId, categoryId, createdAt, updatedAt, deletedAt);

  public bool Delete(DateTime deletedAt)
  {
    if (DeletedAt.HasValue)
    {
      return false;
    }

    DeletedAt = deletedAt;
    return true;
  }
}
