using api.Models.Database;
using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Domain.Investments;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Infrastructure.Persistence.Investments;

public sealed class InvestmentRepository(DatabaseContext context) : IInvestmentRepository
{
  public async Task<Investment?> GetAsync(
    Guid id,
    bool includeDeleted,
    CancellationToken cancellationToken = default
  )
  {
    var model = await context.Investments
      .AsNoTracking()
      .FirstOrDefaultAsync(item =>
        item.Id == id &&
        (includeDeleted || item.Deleted_at == null),
        cancellationToken
      );

    return model is null ? null : InvestmentPersistenceMapper.ToDomain(model);
  }

  public async Task<IReadOnlyList<Investment>> ListActiveAsync(
    CancellationToken cancellationToken = default
  )
  {
    var models = await context.Investments
      .AsNoTracking()
      .Where(item => item.Deleted_at == null)
      .ToListAsync(cancellationToken);

    return models.Select(InvestmentPersistenceMapper.ToDomain).ToList();
  }

  public async Task<InvestmentPosition?> GetPositionAsync(
    Guid investmentId,
    DateTime date,
    CancellationToken cancellationToken = default
  )
  {
    var day = date.Date;
    var model = await context.InvestmentPositions
      .AsNoTracking()
      .FirstOrDefaultAsync(item =>
        item.InvestmentId == investmentId &&
        item.Date == day,
        cancellationToken
      );

    return model is null ? null : InvestmentPersistenceMapper.ToDomain(model);
  }

  public void Add(Investment investment) =>
    context.Investments.Add(InvestmentPersistenceMapper.ToModel(investment));

  public void Update(Investment investment)
  {
    var model = InvestmentPersistenceMapper.ToModel(investment);
    var tracked = context.Investments.Local.FirstOrDefault(item => item.Id == investment.Id);
    if (tracked is null)
    {
      context.Investments.Update(model);
      return;
    }

    context.Entry(tracked).CurrentValues.SetValues(model);
  }

  public void AddPosition(InvestmentPosition position) =>
    context.InvestmentPositions.Add(InvestmentPersistenceMapper.ToModel(position));

  public void UpdatePosition(InvestmentPosition position)
  {
    var model = InvestmentPersistenceMapper.ToModel(position);
    var tracked = context.InvestmentPositions.Local.FirstOrDefault(item => item.Id == position.Id);
    if (tracked is null)
    {
      context.InvestmentPositions.Update(model);
      return;
    }

    context.Entry(tracked).CurrentValues.SetValues(model);
  }
}
