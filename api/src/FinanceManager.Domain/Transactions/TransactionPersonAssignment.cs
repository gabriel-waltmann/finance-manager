namespace FinanceManager.Domain.Transactions;

public sealed class TransactionPersonAssignment
{
  private TransactionPersonAssignment(
    Guid id,
    Guid personId,
    Guid transactionId,
    DateTime createdAt,
    DateTime? updatedAt,
    DateTime? deletedAt
  )
  {
    Id = id;
    PersonId = personId;
    TransactionId = transactionId;
    CreatedAt = createdAt;
    UpdatedAt = updatedAt;
    DeletedAt = deletedAt;
  }

  public Guid Id { get; }
  public Guid PersonId { get; private set; }
  public Guid TransactionId { get; private set; }
  public DateTime CreatedAt { get; }
  public DateTime? UpdatedAt { get; private set; }
  public DateTime? DeletedAt { get; private set; }

  public static TransactionPersonAssignment Create(
    Guid id,
    Guid personId,
    Guid transactionId,
    DateTime createdAt
  ) => new(id, personId, transactionId, createdAt, null, null);

  public static TransactionPersonAssignment Restore(
    Guid id,
    Guid personId,
    Guid transactionId,
    DateTime createdAt,
    DateTime? updatedAt,
    DateTime? deletedAt
  ) => new(id, personId, transactionId, createdAt, updatedAt, deletedAt);

  public bool Reassign(Guid personId, Guid transactionId, DateTime updatedAt)
  {
    if (PersonId == personId && TransactionId == transactionId)
    {
      return false;
    }

    PersonId = personId;
    TransactionId = transactionId;
    UpdatedAt = updatedAt;
    return true;
  }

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
