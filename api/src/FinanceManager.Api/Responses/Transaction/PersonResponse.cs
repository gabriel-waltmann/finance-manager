using System.Text.Json.Serialization;

namespace api.Responses.Transaction;

public sealed class PersonResponse
{
  public required Guid Id { get; init; }
  public required string Name { get; init; }
  public required string Email { get; init; }
  public required string PhoneNumber { get; init; }

  [JsonPropertyName("created_at")]
  public required DateTime CreatedAt { get; init; }

  [JsonPropertyName("updated_at")]
  public DateTime? UpdatedAt { get; init; }

  [JsonPropertyName("deleted_at")]
  public DateTime? DeletedAt { get; init; }
}
