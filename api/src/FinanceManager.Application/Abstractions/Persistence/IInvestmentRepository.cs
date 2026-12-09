using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Abstractions.Persistence;

public interface IInvestmentRepository
{
  Task<Investment?> GetAsync(
    Guid id,
    bool includeDeleted,
    CancellationToken cancellationToken = default
  );

  Task<IReadOnlyList<Investment>> ListActiveAsync(CancellationToken cancellationToken = default);

  Task<InvestmentPosition?> GetPositionAsync(
    Guid investmentId,
    DateTime date,
    CancellationToken cancellationToken = default
  );

  void Add(Investment investment);
  void Update(Investment investment);
  void AddPosition(InvestmentPosition position);
  void UpdatePosition(InvestmentPosition position);
}
