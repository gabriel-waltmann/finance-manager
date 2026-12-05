namespace api.Requests.Transaction;

public class AutoAssignTransactionsRequest
{
  public AutoAssignTransactionFilterRequest Filter { get; set; } = new();
  public string PersonAction { get; set; } = "unchanged";
  public Guid? TargetPersonId { get; set; }
  public string CategoryAction { get; set; } = "unchanged";
  public List<Guid> TargetCategoryIds { get; set; } = [];
}
