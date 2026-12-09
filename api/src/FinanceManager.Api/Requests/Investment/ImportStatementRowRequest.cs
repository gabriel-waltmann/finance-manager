using System.Text.Json.Serialization;
using FinanceManager.Domain.Investments;

namespace api.Requests.Investment;

public class ImportStatementRowRequest
{
  public Guid? MatchedInvestmentId { get; set; }

  [JsonConverter(typeof(JsonStringEnumConverter))]
  public InvestmentType? Type { get; set; }
  public required string Name { get; set; }
  public string? Ticker { get; set; }
  public required string Institution { get; set; }
  public DateTime? MaturityDate { get; set; }
  public int LiquidityDays { get; set; }
  public PositionValuesRequest Position { get; set; } = new();
}
