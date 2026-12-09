namespace api.Responses.Investment;

public sealed class ListInvestmentResponse
{
  public required List<WalletItemResponse> Investments { get; init; }
}
