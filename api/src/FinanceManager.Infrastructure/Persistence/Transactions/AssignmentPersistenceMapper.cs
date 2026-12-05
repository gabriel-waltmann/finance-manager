using api.Models.TransactionCategory;
using api.Models.TransactionPerson;
using FinanceManager.Domain.Transactions;

namespace FinanceManager.Infrastructure.Persistence.Transactions;

internal static class AssignmentPersistenceMapper
{
  public static TransactionPersonAssignment ToDomain(TransactionPersonModel model) =>
    TransactionPersonAssignment.Restore(
      model.Id,
      model.PersonId,
      model.TransactionId,
      model.Created_at,
      model.Updated_at,
      model.Deleted_at
    );

  public static TransactionCategoryAssignment ToDomain(TransactionCategoryModel model) =>
    TransactionCategoryAssignment.Restore(
      model.Id,
      model.TransactionId,
      model.CategoryId,
      model.Created_at,
      model.Updated_at,
      model.Deleted_at
    );

  public static TransactionPersonModel ToModel(TransactionPersonAssignment assignment) => new()
  {
    Id = assignment.Id,
    PersonId = assignment.PersonId,
    TransactionId = assignment.TransactionId,
    Created_at = assignment.CreatedAt,
    Updated_at = assignment.UpdatedAt,
    Deleted_at = assignment.DeletedAt
  };

  public static TransactionCategoryModel ToModel(TransactionCategoryAssignment assignment) => new()
  {
    Id = assignment.Id,
    TransactionId = assignment.TransactionId,
    CategoryId = assignment.CategoryId,
    Created_at = assignment.CreatedAt,
    Updated_at = assignment.UpdatedAt,
    Deleted_at = assignment.DeletedAt
  };
}
