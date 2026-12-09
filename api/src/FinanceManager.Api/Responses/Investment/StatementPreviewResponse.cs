namespace api.Responses.Investment;

public sealed class StatementPreviewResponse
{
  public required Guid FileId { get; init; }
  public required DateTime Date { get; init; }
  public required List<StatementPreviewRowResponse> Rows { get; init; }
}
