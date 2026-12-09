using System.Text.Json;
using api.Controllers.Investment;
using api.Models.Database;
using api.Requests.Common;
using api.Requests.Investment;
using api.Responses.Investment;
using FinanceManager.Application.Investments.Create;
using FinanceManager.Application.Investments.Delete;
using FinanceManager.Application.Investments.RecordPosition;
using FinanceManager.Application.Investments.Update;
using FinanceManager.Domain.Investments;
using FinanceManager.Infrastructure.Persistence.Investments;
using FinanceManager.Infrastructure.Persistence.Transactions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace FinanceManager.Tests.Controllers;

public sealed class InvestmentContractTests
{
  private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

  [Fact]
  public void Investment_type_round_trips_as_string()
  {
    var request = JsonSerializer.Deserialize<CreateInvestmentRequest>(
      """{"type":"Fii","name":"X","institution":"Nubank","liquidityDays":2}""",
      Web
    );
    var json = JsonSerializer.Serialize(new InvestmentResponse
    {
      Id = Guid.NewGuid(),
      Type = InvestmentType.Fii,
      Name = "X",
      Ticker = "ABCD11",
      Institution = "Nubank",
      MaturityDate = null,
      LiquidityDays = 2,
      CreatedAt = DateTime.UtcNow
    }, Web);

    Assert.Equal(InvestmentType.Fii, request!.Type);
    Assert.Contains("\"type\":\"Fii\"", json);
    Assert.Contains("\"created_at\"", json);
    Assert.DoesNotContain("\"createdAt\"", json);
  }

  [Fact]
  public async Task Investment_controllers_map_statuses()
  {
    await using var context = new DatabaseContext(
      new DbContextOptionsBuilder<DatabaseContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .Options
    );
    var repository = new InvestmentRepository(context);
    var unitOfWork = new EfUnitOfWork(context);
    var route = new RouteIdRequest { Id = Guid.NewGuid() };
    var create = new CreateInvestmentController(
      NullLogger<CreateInvestmentController>.Instance,
      new CreateInvestmentHandler(repository, unitOfWork, TimeProvider.System)
    );
    var update = new UpdateInvestmentController(
      NullLogger<UpdateInvestmentController>.Instance,
      new UpdateInvestmentHandler(repository, unitOfWork, TimeProvider.System)
    );
    var delete = new DeleteInvestmentController(
      NullLogger<DeleteInvestmentController>.Instance,
      new DeleteInvestmentHandler(repository, unitOfWork, TimeProvider.System)
    );
    var record = new RecordInvestmentPositionController(
      NullLogger<RecordInvestmentPositionController>.Instance,
      new RecordInvestmentPositionHandler(repository, unitOfWork, TimeProvider.System)
    );

    var created = await create.ExecuteAsync(new CreateInvestmentRequest
    {
      Type = InvestmentType.Fii,
      Name = "Fund",
      Ticker = "ABCD11",
      Institution = "Nubank",
      LiquidityDays = 2,
      Position = new InvestmentPositionRequest { Date = new DateTime(2026, 12, 8), GrossBalance = 95.40m }
    }, CancellationToken.None);
    var missingUpdate = await update.ExecuteAsync(route, new UpdateInvestmentRequest
    {
      Type = InvestmentType.Fii,
      Name = "Fund",
      Institution = "Nubank",
      LiquidityDays = 2
    }, CancellationToken.None);
    var missingDelete = await delete.ExecuteAsync(route, CancellationToken.None);
    var missingRecord = await record.ExecuteAsync(
      route,
      new InvestmentPositionRequest { Date = new DateTime(2026, 12, 8), GrossBalance = 1m },
      CancellationToken.None
    );

    var createdResult = Assert.IsType<ObjectResult>(created.Result);
    Assert.Equal(201, createdResult.StatusCode);
    Assert.Equal(95.40m, Assert.IsType<WalletItemResponse>(createdResult.Value).LatestPosition!.NetBalance);
    Assert.Equal(404, Assert.IsType<ObjectResult>(missingUpdate).StatusCode);
    Assert.Equal(200, Assert.IsType<StatusCodeResult>(missingDelete).StatusCode);
    Assert.Equal(404, Assert.IsType<ObjectResult>(missingRecord.Result).StatusCode);
  }

  [Theory]
  [InlineData(typeof(ListInvestmentController), "/investments")]
  [InlineData(typeof(CreateInvestmentController), "/investment")]
  [InlineData(typeof(UpdateInvestmentController), "/investment/{id}")]
  [InlineData(typeof(DeleteInvestmentController), "/investment/{id}")]
  [InlineData(typeof(RecordInvestmentPositionController), "/investment/{id}/position")]
  public void Investment_controllers_use_the_spec_routes(Type controllerType, string expectedRoute)
  {
    var route = controllerType.GetCustomAttributes(typeof(RouteAttribute), true)
      .Cast<RouteAttribute>()
      .Single();

    Assert.Equal(expectedRoute, route.Template);
  }
}
