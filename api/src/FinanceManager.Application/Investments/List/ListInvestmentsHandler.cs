using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Investments.Contracts;

namespace FinanceManager.Application.Investments.List;

public sealed class ListInvestmentsHandler(IInvestmentReadRepository repository)
{
  public Task<IReadOnlyList<WalletItemData>> ExecuteAsync(
    CancellationToken cancellationToken = default
  ) => repository.ListWalletAsync(cancellationToken);
}
