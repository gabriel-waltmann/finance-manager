using System.Text.Json.Serialization;
using FinanceManager.Domain.Investments;

namespace api.Responses.Investment;

public sealed class InvestmentResponse
{
  public required Guid Id { get; init; }

  [JsonConverter(typeof(JsonStringEnumConverter))]
  public required InvestmentType Type { get; init; }

  public required string Name { get; init; }
  public string? Ticker { get; init; }
  public required string Institution { get; init; }
  public DateTime? MaturityDate { get; init; }
  public required int LiquidityDays { get; init; }

  [JsonPropertyName("created_at")]
  public required DateTime CreatedAt { get; init; }

  [JsonPropertyName("updated_at")]
  public DateTime? UpdatedAt { get; init; }

  [JsonPropertyName("deleted_at")]
  public DateTime? DeletedAt { get; init; }
}
