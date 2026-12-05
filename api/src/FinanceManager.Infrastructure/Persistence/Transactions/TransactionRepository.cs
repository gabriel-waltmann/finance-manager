using api.Models.Database;
using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Domain.Transactions;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Infrastructure.Persistence.Transactions;

public sealed class TransactionRepository(DatabaseContext context) : ITransactionRepository
{
  public Task<bool> ExistsActiveDuplicateAsync(
    DateTime date,
    string title,
    decimal amount,
    CancellationToken cancellationToken = default
  ) => context.Transactions.AnyAsync(item =>
    item.Deleted_at == null &&
    item.Date == date &&
    item.Title == title &&
    item.Amount == amount,
    cancellationToken
  );

  public async Task<Transaction?> GetAsync(
    Guid id,
    bool includeDeleted,
    CancellationToken cancellationToken = default
  )
  {
    var model = await context.Transactions
      .AsNoTracking()
      .FirstOrDefaultAsync(item =>
        item.Id == id &&
        (includeDeleted || item.Deleted_at == null),
        cancellationToken
      );

    return model is null ? null : TransactionPersistenceMapper.ToDomain(model);
  }

  public void Add(Transaction transaction) =>
    context.Transactions.Add(TransactionPersistenceMapper.ToModel(transaction));

  public void Update(Transaction transaction)
  {
    var model = TransactionPersistenceMapper.ToModel(transaction);
    var tracked = context.Transactions.Local.FirstOrDefault(item => item.Id == transaction.Id);
    if (tracked is null)
    {
      context.Transactions.Update(model);
      return;
    }

    context.Entry(tracked).CurrentValues.SetValues(model);
  }
}
