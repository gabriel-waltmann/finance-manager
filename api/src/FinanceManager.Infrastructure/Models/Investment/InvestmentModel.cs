using System.ComponentModel.DataAnnotations.Schema;
using FinanceManager.Domain.Investments;

namespace api.Models.Investment;

[Table("investments")]
public class InvestmentModel
{
  [Column("id")]
  public required Guid Id { get; set; }

  [Column("type")]
  public required InvestmentType Type { get; set; }

  [Column("name")]
  public required string Name { get; set; }

  [Column("ticker")]
  public string? Ticker { get; set; }

  [Column("institution")]
  public required string Institution { get; set; }

  [Column("maturity_date")]
  public DateTime? Maturity_date { get; set; }

  [Column("liquidity_days")]
  public required int Liquidity_days { get; set; }

  [Column("created_at")]
  public required DateTime Created_at { get; set; }

  [Column("updated_at")]
  public DateTime? Updated_at { get; set; }

  [Column("deleted_at")]
  public DateTime? Deleted_at { get; set; }
}
