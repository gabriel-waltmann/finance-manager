using FinanceManager.Domain.Transactions;

namespace FinanceManager.Application.Transactions.Contracts;

public static class TransactionContractMapper
{
  public static TransactionData ToData(Transaction transaction) => new(
    transaction.Id,
    transaction.Date,
    transaction.Title,
    transaction.Amount,
    transaction.CreatedAt,
    transaction.UpdatedAt,
    transaction.DeletedAt
  );

  public static TransactionPersonData ToData(TransactionPersonAssignment assignment) => new(
    assignment.Id,
    assignment.PersonId,
    assignment.TransactionId,
    assignment.CreatedAt,
    assignment.UpdatedAt,
    assignment.DeletedAt
  );

  public static TransactionCategoryData ToData(TransactionCategoryAssignment assignment) => new(
    assignment.Id,
    assignment.TransactionId,
    assignment.CategoryId,
    assignment.CreatedAt,
    assignment.UpdatedAt,
    assignment.DeletedAt
  );
}
