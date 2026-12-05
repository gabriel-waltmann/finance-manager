using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Create;
using FinanceManager.Domain.Transactions;

namespace FinanceManager.Tests.Application;

public sealed class CreateTransactionHandlerTests
{
  [Fact]
  public async Task Create_uses_the_supplied_clock_and_one_unit_of_work()
  {
    var now = new DateTimeOffset(2026, 2, 3, 4, 5, 6, TimeSpan.Zero);
    var repository = new TransactionRepositoryFake();
    var unitOfWork = new UnitOfWorkFake();
    var handler = new CreateTransactionHandler(
      repository,
      unitOfWork,
      new FixedTimeProvider(now)
    );

    var result = await handler.ExecuteAsync(new CreateTransactionCommand(
      now.UtcDateTime.Date,
      "Merchant",
      -12.50m
    ));

    Assert.Equal(now.UtcDateTime, result.CreatedAt);
    Assert.Equal(result.Id, repository.Added!.Id);
    Assert.Equal(1, unitOfWork.SaveCount);
  }

  [Fact]
  public async Task Create_rejects_an_active_duplicate_before_writing()
  {
    var repository = new TransactionRepositoryFake { DuplicateExists = true };
    var unitOfWork = new UnitOfWorkFake();
    var handler = new CreateTransactionHandler(repository, unitOfWork, TimeProvider.System);

    await Assert.ThrowsAsync<TransactionAlreadyExistsException>(() => handler.ExecuteAsync(
      new CreateTransactionCommand(DateTime.UtcNow.Date, "Merchant", -12.50m)
    ));

    Assert.Null(repository.Added);
    Assert.Equal(0, unitOfWork.SaveCount);
  }

  private sealed class TransactionRepositoryFake : ITransactionRepository
  {
    public bool DuplicateExists { get; init; }
    public Transaction? Added { get; private set; }

    public Task<bool> ExistsActiveDuplicateAsync(
      DateTime date,
      string title,
      decimal amount,
      CancellationToken cancellationToken = default
    ) => Task.FromResult(DuplicateExists);

    public Task<Transaction?> GetAsync(
      Guid id,
      bool includeDeleted,
      CancellationToken cancellationToken = default
    ) => Task.FromResult<Transaction?>(null);

    public void Add(Transaction transaction) => Added = transaction;
    public void Update(Transaction transaction) => throw new NotSupportedException();
  }

  private sealed class UnitOfWorkFake : IUnitOfWork
  {
    public int SaveCount { get; private set; }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
      SaveCount++;
      return Task.CompletedTask;
    }
  }

  private sealed class FixedTimeProvider(DateTimeOffset value) : TimeProvider
  {
    public override DateTimeOffset GetUtcNow() => value;
  }
}
