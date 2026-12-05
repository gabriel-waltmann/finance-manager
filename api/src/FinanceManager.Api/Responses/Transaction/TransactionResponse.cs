using System.Text.Json.Serialization;

namespace api.Responses.Transaction;

public sealed class TransactionResponse
{
  public required Guid Id { get; init; }
  public required DateTime Date { get; init; }
  public required string Title { get; init; }
  public required decimal Amount { get; init; }

  [JsonPropertyName("created_at")]
  public required DateTime CreatedAt { get; init; }

  [JsonPropertyName("updated_at")]
  public DateTime? UpdatedAt { get; init; }

  [JsonPropertyName("deleted_at")]
  public DateTime? DeletedAt { get; init; }
}
