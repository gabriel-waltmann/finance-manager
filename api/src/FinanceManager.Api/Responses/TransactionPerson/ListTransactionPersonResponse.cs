using api.Responses.Transaction;

namespace api.Responses.TransactionPerson;

public class ListTransactionPersonResponse
{
  public required List<TransactionPersonResponse> TransactionPersons { get; set; }
}
