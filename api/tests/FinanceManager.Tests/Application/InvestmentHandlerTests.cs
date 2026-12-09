using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Application.Investments.Create;
using FinanceManager.Application.Investments.Delete;
using FinanceManager.Application.Investments.Update;
using FinanceManager.Domain.Investments;
using FinanceManager.Tests.Application.Fakes;

namespace FinanceManager.Tests.Application;

public sealed class InvestmentHandlerTests
{
  private static readonly DateTimeOffset Now = new(2026, 12, 9, 12, 0, 0, TimeSpan.Zero);

  private readonly InvestmentRepositoryFake _repository = new();
  private readonly CountingUnitOfWork _unitOfWork = new();
  private readonly FixedTimeProvider _clock = new(Now);

  private static CreateInvestmentCommand CreateCommand(PositionEntry? position) => new(
    InvestmentType.Fii, "Fundo Exemplo Renda", "ABCD11", "Nubank", null, 2, position
  );

  private Investment SeedInvestment()
  {
    var investment = Investment.Create(
      Guid.NewGuid(), InvestmentType.Fii, "Fund", "ABCD11", "Nubank", null, 2,
      Now.UtcDateTime.AddDays(-30)
    );
    _repository.Investments.Add(investment);
    return investment;
  }

  [Fact]
  public async Task Create_with_position_saves_both_in_one_unit_of_work()
  {
    var handler = new CreateInvestmentHandler(_repository, _unitOfWork, _clock);

    var result = await handler.ExecuteAsync(CreateCommand(new PositionEntry(
      new DateTime(2026, 12, 8),
      new PositionValues(10m, null, 95.40m, 0m, 0m, 0m)
    )));

    Assert.NotNull(result.LatestPosition);
    Assert.Equal(95.40m, result.LatestPosition!.GrossBalance);
    Assert.Equal(result.Investment.Id, result.LatestPosition.InvestmentId);
    Assert.Single(_repository.Investments);
    Assert.Single(_repository.Positions);
    Assert.Equal(1, _unitOfWork.SaveCount);
    Assert.Equal(Now.UtcDateTime, result.Investment.CreatedAt);
  }

  [Fact]
  public async Task Create_without_position_returns_null_latest_position()
  {
    var handler = new CreateInvestmentHandler(_repository, _unitOfWork, _clock);

    var result = await handler.ExecuteAsync(CreateCommand(null));

    Assert.Null(result.LatestPosition);
    Assert.Single(_repository.Investments);
    Assert.Empty(_repository.Positions);
    Assert.Equal(1, _unitOfWork.SaveCount);
  }

  [Fact]
  public async Task Update_throws_for_deleted_investment()
  {
    var investment = SeedInvestment();
    investment.Delete(Now.UtcDateTime.AddDays(-1));
    var handler = new UpdateInvestmentHandler(_repository, _unitOfWork, _clock);

    await Assert.ThrowsAsync<InvestmentNotFoundException>(() => handler.ExecuteAsync(
      new UpdateInvestmentCommand(
        investment.Id, InvestmentType.Fii, "Renamed", null, "Nubank", null, 2
      )
    ));

    Assert.Equal(0, _unitOfWork.SaveCount);
  }

  [Fact]
  public async Task Delete_keeps_positions()
  {
    var investment = SeedInvestment();
    _repository.Positions.Add(InvestmentPosition.Create(
      Guid.NewGuid(), investment.Id, new DateTime(2026, 12, 8), 10m, null, 95.40m, 0m, 0m, 0m,
      null, Now.UtcDateTime
    ));
    var handler = new DeleteInvestmentHandler(_repository, _unitOfWork, _clock);

    await handler.ExecuteAsync(investment.Id);

    Assert.Single(_repository.Positions);
    Assert.Equal(Now.UtcDateTime, _repository.Investments.Single().DeletedAt);
    Assert.Equal(1, _unitOfWork.SaveCount);
  }
}
