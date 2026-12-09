using api.Requests.Investment;

namespace api.Normalization.Investment;

public sealed class ImportStatementRequestNormalizer : RequestNormalizer<ImportStatementRequest>
{
  private readonly ImportStatementRowRequestNormalizer _rowNormalizer = new();

  public override void Normalize(ImportStatementRequest request)
  {
    foreach (var row in request.Rows ?? [])
    {
      if (row is not null)
      {
        _rowNormalizer.Normalize(row);
      }
    }
  }
}
