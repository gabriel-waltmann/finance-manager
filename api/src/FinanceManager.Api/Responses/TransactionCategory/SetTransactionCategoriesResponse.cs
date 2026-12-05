using api.Responses.Transaction;

namespace api.Responses.TransactionCategory;

public class SetTransactionCategoriesResponse
{
  public required List<TransactionCategoryResponse> TransactionCategories { get; set; }
  public required List<CategoryResponse> Categories { get; set; }
}
