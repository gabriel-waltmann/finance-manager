namespace api.Responses.Transaction;

public class GetTransactionResponse
{
  public required TransactionResponse Transaction { get; set; }
  public TransactionPersonResponse? TransactionPerson { get; set; }
  public PersonResponse? Person { get; set; }
  public required List<TransactionCategoryResponse> TransactionCategories { get; set; }
  public required List<CategoryResponse> Categories { get; set; }
}
