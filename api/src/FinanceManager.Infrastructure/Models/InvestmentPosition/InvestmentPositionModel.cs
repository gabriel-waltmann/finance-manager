using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models.InvestmentPosition;

[Table("investment_positions")]
public class InvestmentPositionModel
{
  [Column("id")]
  public required Guid Id { get; set; }

  [Column("investment_id")]
  public required Guid InvestmentId { get; set; }

  [Column("date")]
  public required DateTime Date { get; set; }

  [Column("quantity")]
  public decimal? Quantity { get; set; }

  [Column("invested_amount")]
  public decimal? Invested_amount { get; set; }

  [Column("gross_balance")]
  public required decimal Gross_balance { get; set; }

  [Column("income_tax")]
  public required decimal Income_tax { get; set; }

  [Column("iof")]
  public required decimal Iof { get; set; }

  [Column("fees")]
  public required decimal Fees { get; set; }

  [Column("file_id")]
  public Guid? FileId { get; set; }

  [Column("created_at")]
  public required DateTime Created_at { get; set; }

  [Column("updated_at")]
  public DateTime? Updated_at { get; set; }
}
