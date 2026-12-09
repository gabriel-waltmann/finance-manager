using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;

namespace FinanceManager.Application.Investments.Delete;

public sealed class DeleteInvestmentHandler(
  IInvestmentRepository repository,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
  {
    var investment = await repository.GetAsync(id, true, cancellationToken)
      ?? throw new InvestmentNotFoundException();

    investment.Delete(timeProvider.GetUtcNow().UtcDateTime);
    repository.Update(investment);
    await unitOfWork.SaveChangesAsync(cancellationToken);
  }
}
