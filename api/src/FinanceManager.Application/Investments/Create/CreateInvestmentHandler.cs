using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Domain.Investments;

namespace FinanceManager.Application.Investments.Create;

public sealed class CreateInvestmentHandler(
  IInvestmentRepository repository,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task<WalletItemData> ExecuteAsync(
    CreateInvestmentCommand command,
    CancellationToken cancellationToken = default
  )
  {
    var now = timeProvider.GetUtcNow().UtcDateTime;
    var investment = Investment.Create(
      Guid.NewGuid(),
      command.Type,
      command.Name,
      command.Ticker,
      command.Institution,
      command.MaturityDate,
      command.LiquidityDays,
      now
    );
    repository.Add(investment);

    InvestmentPosition? position = null;
    if (command.Position is not null)
    {
      var values = command.Position.Values;
      position = InvestmentPosition.Create(
        Guid.NewGuid(),
        investment.Id,
        command.Position.Date,
        values.Quantity,
        values.InvestedAmount,
        values.GrossBalance,
        values.IncomeTax,
        values.Iof,
        values.Fees,
        null,
        now
      );
      repository.AddPosition(position);
    }

    await unitOfWork.SaveChangesAsync(cancellationToken);

    return new WalletItemData(
      InvestmentContractMapper.ToData(investment),
      position is null ? null : InvestmentContractMapper.ToData(position)
    );
  }
}
