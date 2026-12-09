using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Application.Investments.RecordPosition;
using FinanceManager.Domain.Investments;
using FinanceManager.Tests.Application.Fakes;

namespace FinanceManager.Tests.Application;

public sealed class RecordInvestmentPositionHandlerTests
{
  private static readonly DateTimeOffset Now = new(2026, 12, 9, 12, 0, 0, TimeSpan.Zero);
  private static readonly DateTime Day = new(2026, 12, 8);
  private static readonly PositionValues Values = new(0.02m, 90m, 100m, 2.50m, 0m, 0.20m);

  private readonly InvestmentRepositoryFake _repository = new();
  private readonly CountingUnitOfWork _unitOfWork = new();

  private RecordInvestmentPositionHandler CreateHandler() =>
    new(_repository, _unitOfWork, new FixedTimeProvider(Now));

  private Investment SeedInvestment()
  {
    var investment = Investment.Create(
      Guid.NewGuid(), InvestmentType.TesouroDireto, "Tesouro IPCA+ 2029", null, "Nubank",
      new DateTime(2029, 5, 15), 1, Now.UtcDateTime.AddDays(-30)
    );
    _repository.Investments.Add(investment);
    return investment;
  }

  private InvestmentPosition SeedPosition(Guid investmentId)
  {
    var position = InvestmentPosition.Create(
      Guid.NewGuid(), investmentId, Day, 0.01m, 45m, 50m, 1m, 0m, 0.10m, null,
      Now.UtcDateTime.AddDays(-1)
    );
    _repository.Positions.Add(position);
    return position;
  }

  [Fact]
  public async Task Record_creates_position_on_new_date()
  {
    var investment = SeedInvestment();

    var result = await CreateHandler().ExecuteAsync(
      new RecordInvestmentPositionCommand(investment.Id, new PositionEntry(Day, Values))
    );

    Assert.Equal(Day, result.Date);
    Assert.Equal(97.30m, result.NetBalance);
    Assert.Null(result.FileId);
    Assert.Equal(1, _repository.AddedPositions);
    Assert.Equal(1, _unitOfWork.SaveCount);
  }

  [Fact]
  public async Task Record_replaces_position_on_same_date()
  {
    var investment = SeedInvestment();
    var existing = SeedPosition(investment.Id);

    var result = await CreateHandler().ExecuteAsync(
      new RecordInvestmentPositionCommand(investment.Id, new PositionEntry(Day, Values))
    );

    Assert.Equal(existing.Id, result.Id);
    Assert.Equal(100m, result.GrossBalance);
    Assert.Equal(Now.UtcDateTime, result.UpdatedAt);
    Assert.Equal(0, _repository.AddedPositions);
    Assert.Equal(1, _repository.UpdatedPositions);
    Assert.Equal(1, _unitOfWork.SaveCount);
  }

  [Fact]
  public async Task Record_with_time_component_replaces_same_day()
  {
    var investment = SeedInvestment();
    var existing = SeedPosition(investment.Id);

    var result = await CreateHandler().ExecuteAsync(new RecordInvestmentPositionCommand(
      investment.Id,
      new PositionEntry(new DateTime(2026, 12, 8, 15, 30, 0), Values)
    ));

    Assert.Equal(existing.Id, result.Id);
    Assert.Equal(Day, result.Date);
    Assert.Equal(0, _repository.AddedPositions);
    Assert.Single(_repository.Positions);
  }

  [Fact]
  public async Task Record_throws_for_unknown_investment()
  {
    await Assert.ThrowsAsync<InvestmentNotFoundException>(() => CreateHandler().ExecuteAsync(
      new RecordInvestmentPositionCommand(Guid.NewGuid(), new PositionEntry(Day, Values))
    ));

    Assert.Equal(0, _unitOfWork.SaveCount);
  }

  [Fact]
  public async Task Record_throws_for_deleted_investment()
  {
    var investment = SeedInvestment();
    investment.Delete(Now.UtcDateTime.AddDays(-1));

    await Assert.ThrowsAsync<InvestmentNotFoundException>(() => CreateHandler().ExecuteAsync(
      new RecordInvestmentPositionCommand(investment.Id, new PositionEntry(Day, Values))
    ));

    Assert.Empty(_repository.Positions);
    Assert.Equal(0, _unitOfWork.SaveCount);
  }
}
