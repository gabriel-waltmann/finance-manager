namespace FinanceManager.Domain.Investments;

public sealed class InvestmentPosition
{
  private InvestmentPosition(
    Guid id,
    Guid investmentId,
    DateTime date,
    decimal? quantity,
    decimal? investedAmount,
    decimal grossBalance,
    decimal incomeTax,
    decimal iof,
    decimal fees,
    Guid? fileId,
    DateTime createdAt,
    DateTime? updatedAt
  )
  {
    Id = id;
    InvestmentId = investmentId;
    Date = date.Date;
    CreatedAt = createdAt;
    UpdatedAt = updatedAt;
    SetValues(quantity, investedAmount, grossBalance, incomeTax, iof, fees, fileId);
  }

  public Guid Id { get; }
  public Guid InvestmentId { get; }
  public DateTime Date { get; }
  public decimal? Quantity { get; private set; }
  public decimal? InvestedAmount { get; private set; }
  public decimal GrossBalance { get; private set; }
  public decimal IncomeTax { get; private set; }
  public decimal Iof { get; private set; }
  public decimal Fees { get; private set; }
  public Guid? FileId { get; private set; }
  public DateTime CreatedAt { get; }
  public DateTime? UpdatedAt { get; private set; }
  public decimal NetBalance => GrossBalance - IncomeTax - Iof - Fees;

  public static InvestmentPosition Create(
    Guid id,
    Guid investmentId,
    DateTime date,
    decimal? quantity,
    decimal? investedAmount,
    decimal grossBalance,
    decimal incomeTax,
    decimal iof,
    decimal fees,
    Guid? fileId,
    DateTime createdAt
  ) => new(id, investmentId, date, quantity, investedAmount, grossBalance, incomeTax, iof, fees, fileId, createdAt, null);

  public static InvestmentPosition Restore(
    Guid id,
    Guid investmentId,
    DateTime date,
    decimal? quantity,
    decimal? investedAmount,
    decimal grossBalance,
    decimal incomeTax,
    decimal iof,
    decimal fees,
    Guid? fileId,
    DateTime createdAt,
    DateTime? updatedAt
  ) => new(id, investmentId, date, quantity, investedAmount, grossBalance, incomeTax, iof, fees, fileId, createdAt, updatedAt);

  public void Replace(
    decimal? quantity,
    decimal? investedAmount,
    decimal grossBalance,
    decimal incomeTax,
    decimal iof,
    decimal fees,
    Guid? fileId,
    DateTime updatedAt
  )
  {
    SetValues(quantity, investedAmount, grossBalance, incomeTax, iof, fees, fileId);
    UpdatedAt = updatedAt;
  }

  private void SetValues(
    decimal? quantity,
    decimal? investedAmount,
    decimal grossBalance,
    decimal incomeTax,
    decimal iof,
    decimal fees,
    Guid? fileId
  )
  {
    EnsureNonNegative(quantity ?? 0m, nameof(quantity));
    EnsureNonNegative(investedAmount ?? 0m, nameof(investedAmount));
    EnsureNonNegative(grossBalance, nameof(grossBalance));
    EnsureNonNegative(incomeTax, nameof(incomeTax));
    EnsureNonNegative(iof, nameof(iof));
    EnsureNonNegative(fees, nameof(fees));

    Quantity = quantity;
    InvestedAmount = investedAmount;
    GrossBalance = grossBalance;
    IncomeTax = incomeTax;
    Iof = iof;
    Fees = fees;
    FileId = fileId;
  }

  private static void EnsureNonNegative(decimal value, string name)
  {
    if (value < 0)
    {
      throw new ArgumentOutOfRangeException(name, "Amounts must not be negative.");
    }
  }
}
