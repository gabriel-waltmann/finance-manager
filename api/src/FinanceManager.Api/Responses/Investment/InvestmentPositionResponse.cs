using System.Text.Json.Serialization;

namespace api.Responses.Investment;

public sealed class InvestmentPositionResponse
{
  public required Guid Id { get; init; }
  public required Guid InvestmentId { get; init; }
  public required DateTime Date { get; init; }
  public decimal? Quantity { get; init; }
  public decimal? InvestedAmount { get; init; }
  public required decimal GrossBalance { get; init; }
  public required decimal IncomeTax { get; init; }
  public required decimal Iof { get; init; }
  public required decimal Fees { get; init; }
  public required decimal NetBalance { get; init; }
  public Guid? FileId { get; init; }

  [JsonPropertyName("created_at")]
  public required DateTime CreatedAt { get; init; }

  [JsonPropertyName("updated_at")]
  public DateTime? UpdatedAt { get; init; }
}
