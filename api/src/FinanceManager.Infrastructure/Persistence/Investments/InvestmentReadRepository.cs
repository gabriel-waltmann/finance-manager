using api.Models.Database;
using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Investments.Contracts;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Infrastructure.Persistence.Investments;

public sealed class InvestmentReadRepository(DatabaseContext context) : IInvestmentReadRepository
{
  public async Task<IReadOnlyList<WalletItemData>> ListWalletAsync(
    CancellationToken cancellationToken = default
  )
  {
    var investments = await context.Investments
      .AsNoTracking()
      .Where(item => item.Deleted_at == null)
      .ToListAsync(cancellationToken);

    var ids = investments.Select(item => item.Id).ToList();
    var latestPositions = await context.InvestmentPositions
      .AsNoTracking()
      .Where(position => ids.Contains(position.InvestmentId))
      .GroupBy(position => position.InvestmentId)
      .Select(group => group.OrderByDescending(position => position.Date).First())
      .ToDictionaryAsync(position => position.InvestmentId, cancellationToken);

    return investments
      .OrderBy(item => item.Type)
      .ThenBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
      .Select(item => new WalletItemData(
        InvestmentContractMapper.ToData(InvestmentPersistenceMapper.ToDomain(item)),
        latestPositions.TryGetValue(item.Id, out var position)
          ? InvestmentContractMapper.ToData(InvestmentPersistenceMapper.ToDomain(position))
          : null
      ))
      .ToList();
  }
}
