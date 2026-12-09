using System.Text.Json.Serialization;
using FinanceManager.Domain.Investments;

namespace api.Responses.Investment;

public sealed class StatementPreviewRowResponse
{
  public Guid? MatchedInvestmentId { get; init; }

  [JsonConverter(typeof(JsonStringEnumConverter))]
  public required InvestmentType Type { get; init; }

  public required string Name { get; init; }
  public string? Ticker { get; init; }
  public required string Institution { get; init; }
  public DateTime? MaturityDate { get; init; }
  public required int LiquidityDays { get; init; }
  public required PositionValuesResponse Position { get; init; }
}
