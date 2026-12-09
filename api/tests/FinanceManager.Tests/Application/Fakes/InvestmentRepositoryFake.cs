using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Domain.Investments;

namespace FinanceManager.Tests.Application.Fakes;

public sealed class InvestmentRepositoryFake : IInvestmentRepository
{
  public List<Investment> Investments { get; } = [];
  public List<InvestmentPosition> Positions { get; } = [];
  public int AddedPositions { get; private set; }
  public int UpdatedPositions { get; private set; }

  public Task<Investment?> GetAsync(
    Guid id,
    bool includeDeleted,
    CancellationToken cancellationToken = default
  ) => Task.FromResult(
    Investments.FirstOrDefault(i => i.Id == id && (includeDeleted || !i.IsDeleted))
  );

  public Task<IReadOnlyList<Investment>> ListActiveAsync(
    CancellationToken cancellationToken = default
  ) => Task.FromResult<IReadOnlyList<Investment>>(
    Investments.Where(i => !i.IsDeleted).ToList()
  );

  public Task<InvestmentPosition?> GetPositionAsync(
    Guid investmentId,
    DateTime date,
    CancellationToken cancellationToken = default
  ) => Task.FromResult(
    Positions.FirstOrDefault(p => p.InvestmentId == investmentId && p.Date == date.Date)
  );

  public void Add(Investment investment) => Investments.Add(investment);

  public void Update(Investment investment) =>
    Investments[Investments.FindIndex(i => i.Id == investment.Id)] = investment;

  public void AddPosition(InvestmentPosition position)
  {
    Positions.Add(position);
    AddedPositions++;
  }

  public void UpdatePosition(InvestmentPosition position)
  {
    Positions[Positions.FindIndex(p => p.Id == position.Id)] = position;
    UpdatedPositions++;
  }
}
