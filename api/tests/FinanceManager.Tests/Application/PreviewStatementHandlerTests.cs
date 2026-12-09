using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Application.Investments.PreviewStatement;
using FinanceManager.Domain.Investments;
using FinanceManager.Tests.Application.Fakes;

namespace FinanceManager.Tests.Application;

public sealed class PreviewStatementHandlerTests
{
  private static readonly DateTimeOffset Now = new(2026, 12, 9, 12, 0, 0, TimeSpan.Zero);
  private static readonly DateTime StatementDate = new(2026, 12, 8);

  private readonly InvestmentRepositoryFake _repository = new();
  private readonly CountingUnitOfWork _unitOfWork = new();
  private readonly FileStoreFake _files = new();

  private PreviewStatementHandler CreateHandler(StatementParserFake parser) =>
    new(parser, _files, _repository, _unitOfWork, new FixedTimeProvider(Now));

  [Fact]
  public async Task Preview_stores_file_once_and_marks_matched_rows()
  {
    var fund = Investment.Create(
      Guid.NewGuid(), InvestmentType.Fii, "Fundo Exemplo Renda", "ABCD11", "Nubank", null, 2,
      Now.UtcDateTime
    );
    _repository.Investments.Add(fund);
    var parser = new StatementParserFake
    {
      Result = new ParsedStatement(StatementDate, [
        new StatementRow(InvestmentType.Fii, "Fundo Exemplo Renda", "ABCD11", "Nubank", null, 2,
          new PositionValues(10m, null, 95.40m, 0m, 0m, 0m)),
        new StatementRow(InvestmentType.Caixinha, "Reserva", null, "Nubank", null, 0,
          new PositionValues(null, null, 1000m, 10m, 0m, 0m))
      ])
    };

    var result = await CreateHandler(parser).ExecuteAsync(
      new PreviewStatementCommand("statement.pdf", [1, 2, 3])
    );

    Assert.Equal([result.FileId], _files.Added);
    Assert.Equal(1, _unitOfWork.SaveCount);
    Assert.Equal(StatementDate, result.Date);
    Assert.Equal(fund.Id, result.Rows[0].MatchedInvestmentId);
    Assert.Null(result.Rows[1].MatchedInvestmentId);
    Assert.Equal("Reserva", result.Rows[1].Row.Name);
    Assert.Empty(_repository.Positions);
  }

  [Fact]
  public async Task Preview_stores_nothing_when_parsing_fails()
  {
    var parser = new StatementParserFake { Failure = new StatementNotRecognizedException() };

    await Assert.ThrowsAsync<StatementNotRecognizedException>(() => CreateHandler(parser).ExecuteAsync(
      new PreviewStatementCommand("statement.pdf", [1, 2, 3])
    ));

    Assert.Empty(_files.Added);
    Assert.Equal(0, _unitOfWork.SaveCount);
  }
}
