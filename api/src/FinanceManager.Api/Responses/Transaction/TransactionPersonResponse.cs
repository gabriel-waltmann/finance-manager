using System.Text.Json.Serialization;

namespace api.Responses.Transaction;

public sealed class TransactionPersonResponse
{
  public required Guid Id { get; init; }
  public required Guid PersonId { get; init; }
  public required Guid TransactionId { get; init; }

  [JsonPropertyName("created_at")]
  public required DateTime CreatedAt { get; init; }

  [JsonPropertyName("updated_at")]
  public DateTime? UpdatedAt { get; init; }

  [JsonPropertyName("deleted_at")]
  public DateTime? DeletedAt { get; init; }
}
