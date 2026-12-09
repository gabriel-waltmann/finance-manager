using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.Contracts;

internal static class InvestmentPositionWriter
{
  // Replaces the balance stored for the entry's day, or adds one. Does not save.
  public static async Task<InvestmentPosition> WriteAsync(
    IInvestmentRepository repository,
    Guid investmentId,
    PositionEntry entry,
    Guid? fileId,
    DateTime now,
    CancellationToken cancellationToken
  )
  {
    var values = entry.Values;
    var existing = await repository.GetPositionAsync(investmentId, entry.Date.Date, cancellationToken);

    if (existing is not null)
    {
      existing.Replace(
        values.Quantity,
        values.InvestedAmount,
        values.GrossBalance,
        values.IncomeTax,
        values.Iof,
        values.Fees,
        fileId,
        now
      );
      repository.UpdatePosition(existing);
      return existing;
    }

    var position = InvestmentPosition.Create(
      Guid.NewGuid(),
      investmentId,
      entry.Date,
      values.Quantity,
      values.InvestedAmount,
      values.GrossBalance,
      values.IncomeTax,
      values.Iof,
      values.Fees,
      fileId,
      now
    );
    repository.AddPosition(position);
    return position;
  }
}
