using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.Statements;

public static class StatementRowMatcher
{
  // Matches, within the row's institution, by ticker first, then by type and name. All ignore case.
  // Deleted investments never match, so re-importing creates a new one.
  public static Investment? Match(
    InvestmentType type,
    string name,
    string? ticker,
    string institution,
    IReadOnlyList<Investment> candidates
  )
  {
    // A holding at another broker is a different investment, even with the same ticker.
    var active = candidates
      .Where(candidate =>
        !candidate.IsDeleted &&
        string.Equals(candidate.Institution, institution.Trim(), StringComparison.OrdinalIgnoreCase))
      .ToList();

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
