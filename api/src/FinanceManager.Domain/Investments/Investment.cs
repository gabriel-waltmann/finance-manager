namespace FinanceManager.Domain.Investments;

public sealed class Investment
{
  private Investment(
    Guid id,
    InvestmentType type,
    string name,
    string? ticker,
    string institution,
    DateTime? maturityDate,
    int liquidityDays,
    DateTime createdAt,
    DateTime? updatedAt,
    DateTime? deletedAt
  )
  {
    Id = id;
    Type = type;
    Name = name;
    Ticker = NormalizeTicker(ticker);
    Institution = institution;
    MaturityDate = maturityDate;
    LiquidityDays = liquidityDays;
    CreatedAt = createdAt;
    UpdatedAt = updatedAt;
    DeletedAt = deletedAt;
  }

  public Guid Id { get; }
  public InvestmentType Type { get; private set; }
  public string Name { get; private set; }
  public string? Ticker { get; private set; }
  public string Institution { get; private set; }
  public DateTime? MaturityDate { get; private set; }
  public int LiquidityDays { get; private set; }
  public DateTime CreatedAt { get; }
  public DateTime? UpdatedAt { get; private set; }
  public DateTime? DeletedAt { get; private set; }
  public bool IsDeleted => DeletedAt is not null;

  public static Investment Create(
    Guid id,
    InvestmentType type,
    string name,
    string? ticker,
    string institution,
    DateTime? maturityDate,
    int liquidityDays,
    DateTime createdAt
  ) => new(id, type, name, ticker, institution, maturityDate, liquidityDays, createdAt, null, null);

  public static Investment Restore(
    Guid id,
    InvestmentType type,
    string name,
    string? ticker,
    string institution,
    DateTime? maturityDate,
    int liquidityDays,
    DateTime createdAt,
    DateTime? updatedAt,
    DateTime? deletedAt
  ) => new(id, type, name, ticker, institution, maturityDate, liquidityDays, createdAt, updatedAt, deletedAt);

  public void Update(
    InvestmentType type,
    string name,
    string? ticker,
    string institution,
    DateTime? maturityDate,
    int liquidityDays,
    DateTime updatedAt
  )
  {
    Type = type;
    Name = name;
    Ticker = NormalizeTicker(ticker);
    Institution = institution;
    MaturityDate = maturityDate;
    LiquidityDays = liquidityDays;
    UpdatedAt = updatedAt;
  }

  public void Delete(DateTime deletedAt) => DeletedAt ??= deletedAt;

  private static string? NormalizeTicker(string? ticker) =>
    string.IsNullOrWhiteSpace(ticker) ? null : ticker.Trim().ToUpperInvariant();
}
