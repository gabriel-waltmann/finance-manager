using api.Responses.TransactionCategory;
using api.Responses.TransactionPerson;
using FinanceManager.Application.TransactionCategories.Set;
using FinanceManager.Application.Transactions.AutoAssign;
using FinanceManager.Application.Transactions.Contracts;

namespace api.Responses.Transaction;

public static class TransactionResponseMapper
{
  public static TransactionResponse Map(TransactionData data) => new()
  {
    Id = data.Id,
    Date = data.Date,
    Title = data.Title,
    Amount = data.Amount,
    CreatedAt = data.CreatedAt,
    UpdatedAt = data.UpdatedAt,
    DeletedAt = data.DeletedAt
  };

  public static TransactionPersonResponse Map(TransactionPersonData data) => new()
  {
    Id = data.Id,
    PersonId = data.PersonId,
    TransactionId = data.TransactionId,
    CreatedAt = data.CreatedAt,
    UpdatedAt = data.UpdatedAt,
    DeletedAt = data.DeletedAt
  };

  public static ListTransactionPersonResponse Map(IReadOnlyList<TransactionPersonData> data) => new()
  {
    TransactionPersons = data.Select(Map).ToList()
  };

  public static TransactionCategoryResponse Map(TransactionCategoryData data) => new()
  {
    Id = data.Id,
    TransactionId = data.TransactionId,
    CategoryId = data.CategoryId,
    CreatedAt = data.CreatedAt,
    UpdatedAt = data.UpdatedAt,
    DeletedAt = data.DeletedAt
  };

  public static PersonResponse Map(PersonData data) => new()
  {
    Id = data.Id,
    Name = data.Name,
    Email = data.Email,
    PhoneNumber = data.PhoneNumber,
    CreatedAt = data.CreatedAt,
    UpdatedAt = data.UpdatedAt,
    DeletedAt = data.DeletedAt
  };

  public static CategoryResponse Map(CategoryData data) => new()
  {
    Id = data.Id,
    Title = data.Title,
    Description = data.Description,
    CreatedAt = data.CreatedAt,
    UpdatedAt = data.UpdatedAt,
    DeletedAt = data.DeletedAt
  };

  public static GetTransactionResponse Map(TransactionDetails details) => new()
  {
    Transaction = Map(details.Transaction),
    TransactionPerson = details.TransactionPerson is null ? null : Map(details.TransactionPerson),
    Person = details.Person is null ? null : Map(details.Person),
    TransactionCategories = details.TransactionCategories.Select(Map).ToList(),
    Categories = details.Categories.Select(Map).ToList()
  };

  public static SetTransactionCategoriesResponse Map(SetTransactionCategoriesResult result) => new()
  {
    TransactionCategories = result.TransactionCategories.Select(Map).ToList(),
    Categories = result.Categories.Select(Map).ToList()
  };

  public static ListTransactionResponse Map(PagedTransactions result) => new()
  {
    Transactions = result.Transactions.Select(Map).ToList(),
    Page = result.Page,
    Limit = result.Limit,
    Total = result.Total,
    TotalPages = result.TotalPages
  };

  public static AutoAssignTransactionsResponse Map(AutoAssignTransactionsResult result) => new()
  {
    MatchedCount = result.MatchedCount,
    PersonChangedCount = result.PersonChangedCount,
    CategoryChangedCount = result.CategoryChangedCount
  };
}
