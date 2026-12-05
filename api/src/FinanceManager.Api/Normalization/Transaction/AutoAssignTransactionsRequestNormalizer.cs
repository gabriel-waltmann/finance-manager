using api.Requests.Transaction;

namespace api.Normalization.Transaction;

public sealed class AutoAssignTransactionsRequestNormalizer :
  RequestNormalizer<AutoAssignTransactionsRequest>
{
  private readonly AutoAssignTransactionFilterRequestNormalizer _filterNormalizer = new();

  public override void Normalize(AutoAssignTransactionsRequest request)
  {
    _filterNormalizer.Normalize(request.Filter);
    request.PersonAction = RequestTextNormalizer.NormalizeIdentifier(request.PersonAction);
    request.CategoryAction = RequestTextNormalizer.NormalizeIdentifier(request.CategoryAction);
  }
}
