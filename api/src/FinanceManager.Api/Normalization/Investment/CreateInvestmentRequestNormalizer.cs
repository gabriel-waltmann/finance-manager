using api.Requests.Investment;

namespace api.Normalization.Investment;

public sealed class CreateInvestmentRequestNormalizer : RequestNormalizer<CreateInvestmentRequest>
{
  public override void Normalize(CreateInvestmentRequest request)
  {
    request.Name = RequestTextNormalizer.NormalizeRequired(request.Name);
    request.Ticker = RequestTextNormalizer.NormalizeOptional(request.Ticker)?.ToUpperInvariant();
    request.Institution = RequestTextNormalizer.NormalizeRequired(request.Institution);
  }
}
