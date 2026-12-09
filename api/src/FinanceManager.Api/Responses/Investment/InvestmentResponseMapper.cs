using api.Requests.Investment;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Application.Investments.ImportStatement;

namespace api.Responses.Investment;

public static class InvestmentResponseMapper
{
  public static InvestmentResponse Map(InvestmentData data) => new()
  {
    Id = data.Id,
    Type = data.Type,
    Name = data.Name,
    Ticker = data.Ticker,
    Institution = data.Institution,
    MaturityDate = data.MaturityDate,
    LiquidityDays = data.LiquidityDays,
    CreatedAt = data.CreatedAt,
    UpdatedAt = data.UpdatedAt,
    DeletedAt = data.DeletedAt
  };

  public static InvestmentPositionResponse Map(InvestmentPositionData data) => new()
  {
    Id = data.Id,
    InvestmentId = data.InvestmentId,
    Date = data.Date,
    Quantity = data.Quantity,
    InvestedAmount = data.InvestedAmount,
    GrossBalance = data.GrossBalance,
    IncomeTax = data.IncomeTax,
    Iof = data.Iof,
    Fees = data.Fees,
    NetBalance = data.NetBalance,
    FileId = data.FileId,
    CreatedAt = data.CreatedAt,
    UpdatedAt = data.UpdatedAt
  };

  public static WalletItemResponse Map(WalletItemData data) => new()
  {
    Investment = Map(data.Investment),
    LatestPosition = data.LatestPosition is null ? null : Map(data.LatestPosition)
  };

  public static ListInvestmentResponse Map(IReadOnlyList<WalletItemData> items) => new()
  {
    Investments = items.Select(Map).ToList()
  };

  public static PositionValues ToValues(PositionValuesRequest request) => new(
    request.Quantity,
    request.InvestedAmount,
    request.GrossBalance,
    request.IncomeTax,
    request.Iof,
    request.Fees
  );

  public static StatementPreviewResponse Map(StatementPreviewData data) => new()
  {
    FileId = data.FileId,
    Date = data.Date,
    Rows = data.Rows.Select(Map).ToList()
  };

  public static StatementPreviewRowResponse Map(StatementPreviewRow data) => new()
  {
    MatchedInvestmentId = data.MatchedInvestmentId,
    Type = data.Row.Type,
    Name = data.Row.Name,
    Ticker = data.Row.Ticker,
    Institution = data.Row.Institution,
    MaturityDate = data.Row.MaturityDate,
    LiquidityDays = data.Row.LiquidityDays,
    Position = new PositionValuesResponse
    {
      Quantity = data.Row.Position.Quantity,
      InvestedAmount = data.Row.Position.InvestedAmount,
      GrossBalance = data.Row.Position.GrossBalance,
      IncomeTax = data.Row.Position.IncomeTax,
      Iof = data.Row.Position.Iof,
      Fees = data.Row.Position.Fees
    }
  };

  public static ImportStatementCommand ToCommand(ImportStatementRequest request) => new(
    request.FileId,
    request.Date!.Value,
    request.Rows.Select(row => new ImportStatementRow(
      row.MatchedInvestmentId,
      row.Type!.Value,
      row.Name,
      row.Ticker,
      row.Institution,
      row.MaturityDate,
      row.LiquidityDays,
      ToValues(row.Position)
    )).ToList()
  );
}
