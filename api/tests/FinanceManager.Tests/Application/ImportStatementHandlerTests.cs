using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Application.Investments.ImportStatement;
using FinanceManager.Domain.Investments;
using FinanceManager.Tests.Application.Fakes;

namespace FinanceManager.Tests.Application;

public sealed class ImportStatementHandlerTests
{
  private static readonly DateTimeOffset Now = new(2026, 12, 9, 12, 0, 0, TimeSpan.Zero);
  private static readonly DateTime StatementDate = new(2026, 12, 8, 15, 30, 0);

  private readonly InvestmentRepositoryFake _repository = new();
  private readonly CountingUnitOfWork _unitOfWork = new();
  private readonly FileStoreFake _files = new();
  private readonly Guid _fileId = Guid.NewGuid();

  public ImportStatementHandlerTests() => _files.Seeded.Add(_fileId);

  private ImportStatementHandler CreateHandler() =>
    new(_files, _repository, _unitOfWork, new FixedTimeProvider(Now));

  private static ImportStatementRow FundRow(Guid? matched = null, decimal gross = 95.40m) => new(
    matched, InvestmentType.Fii, "Fundo Exemplo Renda", "ABCD11", "Nubank", null, 2,
    new PositionValues(10m, null, gross, 0m, 0m, 0m)
  );

  private static ImportStatementRow BoxRow(Guid? matched = null, decimal gross = 1000m) => new(
    matched, InvestmentType.Caixinha, "Reserva", null, "Nubank", null, 0,
    new PositionValues(null, null, gross, 10m, 0m, 0m)
  );

  [Fact]
  public async Task Import_creates_missing_investments_and_links_file()
  {
    await CreateHandler().ExecuteAsync(
      new ImportStatementCommand(_fileId, StatementDate, [FundRow(), BoxRow()])
    );

    Assert.Equal(2, _repository.Investments.Count);
    Assert.Equal(2, _repository.Positions.Count);
    Assert.All(_repository.Positions, position =>
    {
      Assert.Equal(_fileId, position.FileId);
      Assert.Equal(StatementDate.Date, position.Date);
    });
    Assert.Equal("ABCD11", _repository.Investments[0].Ticker);
    Assert.Equal(1, _unitOfWork.SaveCount);
  }

  [Fact]
  public async Task Reimport_replaces_positions_without_duplicates()
  {
    await CreateHandler().ExecuteAsync(
      new ImportStatementCommand(_fileId, StatementDate, [FundRow(), BoxRow()])
    );
    var fundId = _repository.Investments.Single(item => item.Type == InvestmentType.Fii).Id;
    var boxId = _repository.Investments.Single(item => item.Type == InvestmentType.Caixinha).Id;

    await CreateHandler().ExecuteAsync(new ImportStatementCommand(
      _fileId,
      StatementDate,
      [FundRow(fundId, 99m), BoxRow(boxId, 1100m)]
    ));

    Assert.Equal(2, _repository.Investments.Count);
    Assert.Equal(2, _repository.Positions.Count);
    Assert.Equal(99m, _repository.Positions.Single(item => item.InvestmentId == fundId).GrossBalance);
    Assert.Equal(1100m, _repository.Positions.Single(item => item.InvestmentId == boxId).GrossBalance);
  }

  [Fact]
  public async Task Import_does_not_duplicate_when_preview_was_stale()
  {
    var existing = Investment.Create(
      Guid.NewGuid(), InvestmentType.Fii, "Renamed fund", "ABCD11", "Nubank", null, 2,
      Now.UtcDateTime
    );
    _repository.Investments.Add(existing);

    await CreateHandler().ExecuteAsync(new ImportStatementCommand(_fileId, StatementDate, [FundRow()]));

    Assert.Single(_repository.Investments);
    Assert.Equal(existing.Id, _repository.Positions.Single().InvestmentId);
  }

  [Fact]
  public async Task Import_rejects_two_rows_for_the_same_investment()
  {
    await Assert.ThrowsAsync<DuplicateStatementRowException>(() => CreateHandler().ExecuteAsync(
      new ImportStatementCommand(_fileId, StatementDate, [FundRow(), FundRow(gross: 1m)])
    ));

    Assert.Equal(0, _unitOfWork.SaveCount);
  }

  [Fact]
  public async Task Import_throws_for_unknown_matched_investment()
  {
    await Assert.ThrowsAsync<InvestmentNotFoundException>(() => CreateHandler().ExecuteAsync(
      new ImportStatementCommand(_fileId, StatementDate, [FundRow(Guid.NewGuid())])
    ));

    Assert.Equal(0, _unitOfWork.SaveCount);
  }

  [Fact]
  public async Task Import_throws_for_deleted_matched_investment()
  {
    var deleted = Investment.Create(
      Guid.NewGuid(), InvestmentType.Fii, "Fund", "ABCD11", "Nubank", null, 2, Now.UtcDateTime
    );
    deleted.Delete(Now.UtcDateTime);
    _repository.Investments.Add(deleted);

    await Assert.ThrowsAsync<InvestmentNotFoundException>(() => CreateHandler().ExecuteAsync(
      new ImportStatementCommand(_fileId, StatementDate, [FundRow(deleted.Id)])
    ));

    Assert.Empty(_repository.Positions);
    Assert.Equal(0, _unitOfWork.SaveCount);
  }

  [Fact]
  public async Task Import_throws_for_unknown_file()
  {
    await Assert.ThrowsAsync<StatementFileNotFoundException>(() => CreateHandler().ExecuteAsync(
      new ImportStatementCommand(Guid.NewGuid(), StatementDate, [FundRow()])
    ));

    Assert.Empty(_repository.Investments);
    Assert.Equal(0, _unitOfWork.SaveCount);
  }
}
