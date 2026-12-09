namespace api.Responses.Investment;

public sealed class PositionValuesResponse
{
  public decimal? Quantity { get; init; }
  public decimal? InvestedAmount { get; init; }
  public required decimal GrossBalance { get; init; }
  public required decimal IncomeTax { get; init; }
  public required decimal Iof { get; init; }
  public required decimal Fees { get; init; }
}
