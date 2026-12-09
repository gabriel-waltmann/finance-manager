using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Contracts;

namespace FinanceManager.Application.Investments.RecordPosition;

public sealed class RecordInvestmentPositionHandler(
  IInvestmentRepository repository,
  IUnitOfWork unitOfWork,
  TimeProvider timeProvider
)
{
  public async Task<InvestmentPositionData> ExecuteAsync(
    RecordInvestmentPositionCommand command,
    CancellationToken cancellationToken = default
  )
  {
    _ = await repository.GetAsync(command.InvestmentId, false, cancellationToken)
      ?? throw new InvestmentNotFoundException();

    var position = await InvestmentPositionWriter.WriteAsync(
      repository,
      command.InvestmentId,
      command.Entry,
      null,
      timeProvider.GetUtcNow().UtcDateTime,
      cancellationToken
    );
    await unitOfWork.SaveChangesAsync(cancellationToken);

    return InvestmentContractMapper.ToData(position);
  }
}
