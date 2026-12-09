namespace api.Requests.Investment;

public class ImportStatementRequest
{
  public Guid FileId { get; set; }
  public DateTime? Date { get; set; }
  public List<ImportStatementRowRequest> Rows { get; set; } = [];
}
