using api.Requests.Transaction;

namespace api.Normalization.Transaction;

public sealed class AutoAssignTransactionFilterRequestNormalizer :
  RequestNormalizer<AutoAssignTransactionFilterRequest>
{
  public override void Normalize(AutoAssignTransactionFilterRequest request)
  {
    request.Title = RequestTextNormalizer.NormalizeOptional(request.Title);
  }
}
