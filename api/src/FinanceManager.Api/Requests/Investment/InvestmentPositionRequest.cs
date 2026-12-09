namespace api.Requests.Investment;

public class InvestmentPositionRequest : PositionValuesRequest
{
  public DateTime? Date { get; set; }
}
