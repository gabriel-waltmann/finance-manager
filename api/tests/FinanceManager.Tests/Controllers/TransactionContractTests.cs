using System.Text.Json;
using api.Controllers.Transaction;
using api.Controllers.TransactionCategory;
using api.Controllers.TransactionPerson;
using api.Models.Database;
using api.Requests.Common;
using api.Requests.Transaction;
using api.Responses.Transaction;
using FinanceManager.Application.Transactions.AutoAssign;
using FinanceManager.Application.Transactions.Create;
using FinanceManager.Application.Transactions.Delete;
using FinanceManager.Application.Transactions.Get;
using FinanceManager.Application.Transactions.Update;
using FinanceManager.Infrastructure.Persistence.Transactions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace FinanceManager.Tests.Controllers;

public sealed class TransactionContractTests
{
  [Fact]
  public void Transaction_response_keeps_the_existing_timestamp_property_names()
  {
    var response = new TransactionResponse
    {
      Id = Guid.NewGuid(),
      Date = DateTime.UtcNow.Date,
      Title = "Merchant",
      Amount = -10,
      CreatedAt = DateTime.UtcNow,
      UpdatedAt = null,
      DeletedAt = null
    };

    var json = JsonSerializer.Serialize(response, new JsonSerializerOptions(JsonSerializerDefaults.Web));
    using var document = JsonDocument.Parse(json);

    Assert.True(document.RootElement.TryGetProperty("created_at", out _));
    Assert.True(document.RootElement.TryGetProperty("updated_at", out _));
    Assert.True(document.RootElement.TryGetProperty("deleted_at", out _));
    Assert.False(document.RootElement.TryGetProperty("createdAt", out _));
  }

  [Fact]
  public async Task Transaction_controllers_keep_create_conflict_and_idempotent_delete_statuses()
  {
    await using var context = CreateContext();
    var unitOfWork = new EfUnitOfWork(context);
    var repository = new TransactionRepository(context);
    var create = new CreateTransactionController(
      NullLogger<CreateTransactionController>.Instance,
      new CreateTransactionHandler(repository, unitOfWork, TimeProvider.System)
    );
    var request = new CreateTransactionRequest
    {
      Date = new DateTime(2026, 1, 1),
      Title = "Merchant",
      Amount = -10
    };

    var created = await create.ExecuteAsync(request, CancellationToken.None);
    var duplicate = await create.ExecuteAsync(request, CancellationToken.None);
    var delete = new DeleteTransactionController(
      NullLogger<DeleteTransactionController>.Instance,
      new DeleteTransactionHandler(repository, unitOfWork, TimeProvider.System)
    );
    var missingDelete = await delete.ExecuteAsync(
      new RouteIdRequest { Id = Guid.NewGuid() },
      CancellationToken.None
    );

    Assert.Equal(201, Assert.IsType<ObjectResult>(created.Result).StatusCode);
    Assert.Equal(409, Assert.IsType<ObjectResult>(duplicate.Result).StatusCode);
    Assert.Equal(200, Assert.IsType<StatusCodeResult>(missingDelete).StatusCode);
  }

  [Fact]
  public async Task Transaction_controllers_keep_not_found_status_mappings()
  {
    await using var context = CreateContext();
    var repository = new TransactionRepository(context);
    var unitOfWork = new EfUnitOfWork(context);
    var route = new RouteIdRequest { Id = Guid.NewGuid() };
    var get = new GetTransactionController(
      NullLogger<GetTransactionController>.Instance,
      new GetTransactionHandler(new TransactionReadRepository(context))
    );
    var update = new UpdateTransactionController(
      NullLogger<UpdateTransactionController>.Instance,
      new UpdateTransactionHandler(repository, unitOfWork, TimeProvider.System)
    );
    var autoAssign = new AutoAssignTransactionsController(
      NullLogger<AutoAssignTransactionsController>.Instance,
      new AutoAssignTransactionsHandler(
        new TransactionReadRepository(context),
        new TransactionAssignmentRepository(context),
        new ReferenceDataReader(context),
        unitOfWork,
        TimeProvider.System
      )
    );

    var missingGet = await get.ExecuteAsync(route, CancellationToken.None);
    var missingUpdate = await update.ExecuteAsync(
      route,
      new UpdateTransactionRequest
      {
        Date = new DateTime(2026, 1, 1),
        Title = "Missing",
        Amount = -1
      },
      CancellationToken.None
    );
    var missingPerson = await autoAssign.ExecuteAsync(
      new AutoAssignTransactionsRequest
      {
        Filter = new AutoAssignTransactionFilterRequest
        {
          StartDate = new DateTime(2026, 1, 1)
        },
        PersonAction = "set",
        TargetPersonId = Guid.NewGuid()
      },
      CancellationToken.None
    );

    Assert.Equal(404, Assert.IsType<ObjectResult>(missingGet.Result).StatusCode);
    Assert.Equal(500, Assert.IsType<ObjectResult>(missingUpdate).StatusCode);
    Assert.Equal(404, Assert.IsType<ObjectResult>(missingPerson.Result).StatusCode);
  }

  [Theory]
  [InlineData(typeof(CreateTransactionController), "/transaction")]
  [InlineData(typeof(ListTransactionController), "/transactions")]
  [InlineData(typeof(AutoAssignTransactionsController), "/transactions/auto-assign")]
  [InlineData(typeof(CreateTransactionPersonController), "/transaction-person")]
  [InlineData(typeof(ListTransactionPersonController), "/transaction-persons")]
  [InlineData(typeof(SetTransactionCategoriesController), "/transaction/{id}/categories")]
  public void Migrated_controllers_keep_their_routes(Type controllerType, string expectedRoute)
  {
    var route = controllerType.GetCustomAttributes(typeof(RouteAttribute), true)
      .Cast<RouteAttribute>()
      .Single();

    Assert.Equal(expectedRoute, route.Template);
  }

  private static DatabaseContext CreateContext()
  {
    var options = new DbContextOptionsBuilder<DatabaseContext>()
      .UseInMemoryDatabase(Guid.NewGuid().ToString())
      .Options;
    return new DatabaseContext(options);
  }
}
