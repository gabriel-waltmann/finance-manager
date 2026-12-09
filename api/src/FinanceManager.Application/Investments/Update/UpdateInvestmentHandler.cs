using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;

namespace FinanceManager.Application.Investments.Update;

public sealed class UpdateInvestmentHandler(
  IInvestmentRepository repository,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task ExecuteAsync(
    UpdateInvestmentCommand command,
    CancellationToken cancellationToken = default
  )
  {
    var investment = await repository.GetAsync(command.Id, false, cancellationToken)
      ?? throw new InvestmentNotFoundException();

    investment.Update(
      command.Type,
      command.Name,
      command.Ticker,
      command.Institution,
      command.MaturityDate,
      command.LiquidityDays,
      timeProvider.GetUtcNow().UtcDateTime
    );
    repository.Update(investment);
    await unitOfWork.SaveChangesAsync(cancellationToken);
  }
}
