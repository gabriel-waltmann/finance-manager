using api.Models.Job;
using api.Requests.Transaction;
using FinanceManager.Application.Transactions.AutoAssign;
using FinanceManager.Application.Transactions.Contracts;
using FinanceManager.Application.Transactions.List;

namespace api.Mappings;

public static class TransactionRequestMapper
{
  public static ListTransactionsQuery Map(ListTransactionRequest request) => new(
    request.Search,
    new TransactionFilter(
      request.Title,
      request.StartDate,
      request.EndDate,
      request.PersonId,
      request.Unassigned,
      request.CategoryIds,
      request.Uncategorized,
      request.WithDeleted
    ),
    request.Page,
    request.Limit,
    request.Order
  );

  public static AutoAssignTransactionsCommand Map(AutoAssignTransactionsRequest request) => new(
    new TransactionFilter(
      request.Filter.Title,
      request.Filter.StartDate,
      request.Filter.EndDate,
      request.Filter.PersonId,
      request.Filter.Unassigned,
      request.Filter.CategoryId.HasValue ? [request.Filter.CategoryId.Value] : [],
      request.Filter.Uncategorized
    ),
    ParsePersonAction(request.PersonAction),
    request.TargetPersonId,
    ParseCategoryAction(request.CategoryAction),
    request.TargetCategoryIds
  );

  public static TransactionImportJobPayload Map(
    UpladTransactionRequest request,
    Guid jobId,
    Guid fileId,
    Guid fileProcessingId
  ) => new()
  {
    JobId = jobId,
    FileId = fileId,
    FileProcessingId = fileProcessingId,
    CreatedAt = DateTime.UtcNow,
    PersonId = request.PersonId,
    CategoryIds = request.CategoryIds
  };

  private static PersonAssignmentAction ParsePersonAction(string action) => action switch
  {
    "set" => PersonAssignmentAction.Set,
    "clear" => PersonAssignmentAction.Clear,
    _ => PersonAssignmentAction.Unchanged
  };

  private static CategoryAssignmentAction ParseCategoryAction(string action) => action switch
  {
    "add" => CategoryAssignmentAction.Add,
    "replace" => CategoryAssignmentAction.Replace,
    "clear" => CategoryAssignmentAction.Clear,
    _ => CategoryAssignmentAction.Unchanged
  };
}
