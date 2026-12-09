using api.Requests.Investment;

namespace api.Normalization.Investment;

public sealed class ImportStatementRowRequestNormalizer : RequestNormalizer<ImportStatementRowRequest>
{
  public override void Normalize(ImportStatementRowRequest request)
  {
    request.Name = RequestTextNormalizer.NormalizeRequired(request.Name);
    request.Ticker = RequestTextNormalizer.NormalizeOptional(request.Ticker)?.ToUpperInvariant();
    request.Institution = RequestTextNormalizer.NormalizeRequired(request.Institution);
  }
}
