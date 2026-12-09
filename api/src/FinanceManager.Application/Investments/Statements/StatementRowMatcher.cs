using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.Statements;

public static class StatementRowMatcher
{
  // Matches by ticker first, then by type and name. Both ignore case.
  // Deleted investments never match, so re-importing creates a new one.
  public static Investment? Match(
    InvestmentType type,
    string name,
    string? ticker,
    IReadOnlyList<Investment> candidates
  )
  {
    var active = candidates.Where(candidate => !candidate.IsDeleted).ToList();

    if (!string.IsNullOrWhiteSpace(ticker))
    {
      var byTicker = active.FirstOrDefault(candidate =>
        string.Equals(candidate.Ticker, ticker.Trim(), StringComparison.OrdinalIgnoreCase)
      );
      if (byTicker is not null)
      {
        return byTicker;
      }
    }

    return active.FirstOrDefault(candidate =>
      candidate.Type == type &&
      string.Equals(candidate.Name, name.Trim(), StringComparison.OrdinalIgnoreCase)
    );
  }
}
