namespace api.Responses.Investment;

public sealed class WalletItemResponse
{
  public required InvestmentResponse Investment { get; init; }
  public InvestmentPositionResponse? LatestPosition { get; init; }
}
