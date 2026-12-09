using api.Models.Database;
using FinanceManager.Domain.Investments;
using FinanceManager.Infrastructure.Persistence.Investments;
using FinanceManager.Infrastructure.Persistence.Transactions;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Tests.Infrastructure;

public sealed class InvestmentPersistenceTests
{
  private static readonly DateTime Now = new(2026, 12, 9, 12, 0, 0);
  private readonly string _databaseName = Guid.NewGuid().ToString();

  private DatabaseContext CreateContext() => new(
    new DbContextOptionsBuilder<DatabaseContext>()
      .UseInMemoryDatabase(_databaseName)
      .Options
  );

  private static Investment NewInvestment(InvestmentType type, string name, string? ticker = null) =>
    Investment.Create(Guid.NewGuid(), type, name, ticker, "Nubank", null, 0, Now);

  private static InvestmentPosition NewPosition(Guid investmentId, DateTime date, decimal gross) =>
    InvestmentPosition.Create(Guid.NewGuid(), investmentId, date, null, null, gross, 0m, 0m, 0m, null, Now);

  [Fact]
  public async Task Repository_round_trips_investment_and_position()
  {
    var investment = Investment.Create(
      Guid.NewGuid(), InvestmentType.TesouroDireto, "Tesouro IPCA+ 2029", "ipca29", "Nubank",
      new DateTime(2029, 5, 15), 1, Now
    );
    var position = InvestmentPosition.Create(
      Guid.NewGuid(), investment.Id, new DateTime(2026, 12, 8), 0.02m, 90m, 100m, 2.50m, 0m, 0.20m,
      null, Now
    );

    await using (var context = CreateContext())
    {
      var repository = new InvestmentRepository(context);
      repository.Add(investment);
      repository.AddPosition(position);
      await new EfUnitOfWork(context).SaveChangesAsync();
    }

    await using (var context = CreateContext())
    {
      var repository = new InvestmentRepository(context);
      var loaded = await repository.GetAsync(investment.Id, false);
      var loadedPosition = await repository.GetPositionAsync(
        investment.Id,
        new DateTime(2026, 12, 8, 10, 0, 0)
      );

      Assert.NotNull(loaded);
      Assert.Equal(InvestmentType.TesouroDireto, loaded!.Type);
      Assert.Equal("Tesouro IPCA+ 2029", loaded.Name);
      Assert.Equal("IPCA29", loaded.Ticker);
      Assert.Equal("Nubank", loaded.Institution);
      Assert.Equal(new DateTime(2029, 5, 15), loaded.MaturityDate);
      Assert.Equal(1, loaded.LiquidityDays);
      Assert.Equal(Now, loaded.CreatedAt);
      Assert.Null(loaded.DeletedAt);

      Assert.NotNull(loadedPosition);
      Assert.Equal(position.Id, loadedPosition!.Id);
      Assert.Equal(0.02m, loadedPosition.Quantity);
      Assert.Equal(90m, loadedPosition.InvestedAmount);
      Assert.Equal(100m, loadedPosition.GrossBalance);
      Assert.Equal(2.50m, loadedPosition.IncomeTax);
      Assert.Equal(0.20m, loadedPosition.Fees);
      Assert.Null(loadedPosition.FileId);
      Assert.Equal(97.30m, loadedPosition.NetBalance);
    }
  }

  [Fact]
  public async Task Read_repository_returns_latest_position_and_skips_deleted()
  {
    var a = NewInvestment(InvestmentType.Fii, "Fund A", "ABCD11");
    var b = NewInvestment(InvestmentType.Caixinha, "Box B");
    var c = NewInvestment(InvestmentType.Stock, "Deleted C");
    c.Delete(Now);

    await using (var context = CreateContext())
    {
      var repository = new InvestmentRepository(context);
      repository.Add(a);
      repository.Add(b);
      repository.Add(c);
      repository.AddPosition(NewPosition(a.Id, new DateTime(2026, 11, 1), 90m));
      repository.AddPosition(NewPosition(a.Id, new DateTime(2026, 12, 8), 95.40m));
      repository.AddPosition(NewPosition(c.Id, new DateTime(2026, 12, 8), 10m));
      await new EfUnitOfWork(context).SaveChangesAsync();
    }

    await using (var context = CreateContext())
    {
      var result = await new InvestmentReadRepository(context).ListWalletAsync();

      Assert.Equal(2, result.Count);
      Assert.Equal(b.Id, result[0].Investment.Id);
      Assert.Null(result[0].LatestPosition);
      Assert.Equal(a.Id, result[1].Investment.Id);
      Assert.Equal(new DateTime(2026, 12, 8), result[1].LatestPosition!.Date);
      Assert.Equal(95.40m, result[1].LatestPosition!.GrossBalance);
    }
  }
}
