using FinanceManager.Application.Investments.Contracts;

namespace FinanceManager.Application.Abstractions.Persistence;

public interface IInvestmentReadRepository
{
  Task<IReadOnlyList<WalletItemData>> ListWalletAsync(CancellationToken cancellationToken = default);
}
