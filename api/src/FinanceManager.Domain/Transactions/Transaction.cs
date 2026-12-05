namespace FinanceManager.Domain.Transactions;

public sealed class Transaction
{
  private Transaction(
    Guid id,
    DateTime date,
    string title,
    decimal amount,
    DateTime createdAt,
    DateTime? updatedAt,
    DateTime? deletedAt
  )
  {
    Id = id;
    Date = date;
    Title = title;
    Amount = amount;
    CreatedAt = createdAt;
    UpdatedAt = updatedAt;
    DeletedAt = deletedAt;
  }

  public Guid Id { get; }
  public DateTime Date { get; private set; }
  public string Title { get; private set; }
  public decimal Amount { get; private set; }
  public DateTime CreatedAt { get; }
  public DateTime? UpdatedAt { get; private set; }
  public DateTime? DeletedAt { get; private set; }

  public static Transaction Create(
    Guid id,
    DateTime date,
    string title,
    decimal amount,
    DateTime createdAt
  ) => new(id, date, title, amount, createdAt, null, null);

  public static Transaction Restore(
    Guid id,
    DateTime date,
    string title,
    decimal amount,
    DateTime createdAt,
    DateTime? updatedAt,
    DateTime? deletedAt
  ) => new(id, date, title, amount, createdAt, updatedAt, deletedAt);

  public void Update(DateTime date, string title, decimal amount, DateTime updatedAt)
  {
    Date = date;
    Title = title;
    Amount = amount;
    UpdatedAt = updatedAt;
  }

  public void Delete(DateTime deletedAt) => DeletedAt = deletedAt;
}
