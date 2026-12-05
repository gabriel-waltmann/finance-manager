using api.Models.Transaction;
using FinanceManager.Domain.Transactions;

namespace FinanceManager.Infrastructure.Persistence.Transactions;

internal static class TransactionPersistenceMapper
{
  public static Transaction ToDomain(TransactionModel model) => Transaction.Restore(
    model.Id,
    model.Date,
    model.Title,
    model.Amount,
    model.Created_at,
    model.Updated_at,
    model.Deleted_at
  );

  public static TransactionModel ToModel(Transaction transaction) => new()
  {
    Id = transaction.Id,
    Date = transaction.Date,
    Title = transaction.Title,
    Amount = transaction.Amount,
    Created_at = transaction.CreatedAt,
    Updated_at = transaction.UpdatedAt,
    Deleted_at = transaction.DeletedAt
  };
}
