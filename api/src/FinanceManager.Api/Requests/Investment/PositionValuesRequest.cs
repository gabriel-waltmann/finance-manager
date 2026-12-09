namespace api.Requests.Investment;

public class PositionValuesRequest
{
  public decimal? Quantity { get; set; }
  public decimal? InvestedAmount { get; set; }
  public decimal GrossBalance { get; set; }
  public decimal IncomeTax { get; set; }
  public decimal Iof { get; set; }
  public decimal Fees { get; set; }
}
