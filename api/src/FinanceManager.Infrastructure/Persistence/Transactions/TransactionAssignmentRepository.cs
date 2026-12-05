using api.Models.Database;
using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Domain.Transactions;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Infrastructure.Persistence.Transactions;

public sealed class TransactionAssignmentRepository(DatabaseContext context)
  : ITransactionAssignmentRepository
{
  public async Task<TransactionPersonAssignment?> GetPersonAssignmentAsync(
    Guid id,
    bool includeDeleted,
    CancellationToken cancellationToken = default
  )
  {
    var model = await context.TransactionsPerson
      .AsNoTracking()
      .FirstOrDefaultAsync(item =>
        item.Id == id &&
        (includeDeleted || item.Deleted_at == null),
        cancellationToken
      );
    return model is null ? null : AssignmentPersistenceMapper.ToDomain(model);
  }

  public async Task<IReadOnlyList<TransactionPersonAssignment>> ListPersonAssignmentsAsync(
    bool includeDeleted,
    CancellationToken cancellationToken = default
  ) => (await context.TransactionsPerson
      .AsNoTracking()
      .Where(item => includeDeleted || item.Deleted_at == null)
      .ToListAsync(cancellationToken))
    .Select(AssignmentPersistenceMapper.ToDomain)
    .ToList();

  public Task<bool> HasActivePersonAssignmentAsync(
    Guid transactionId,
    Guid? excludingId = null,
    CancellationToken cancellationToken = default
  ) => context.TransactionsPerson.AnyAsync(item =>
    item.TransactionId == transactionId &&
    item.Deleted_at == null &&
    (!excludingId.HasValue || item.Id != excludingId.Value),
    cancellationToken
  );

  public async Task<IReadOnlyList<TransactionPersonAssignment>> GetActivePersonAssignmentsAsync(
    IReadOnlyCollection<Guid> transactionIds,
    CancellationToken cancellationToken = default
  ) => (await context.TransactionsPerson
      .AsNoTracking()
      .Where(item => transactionIds.Contains(item.TransactionId) && item.Deleted_at == null)
      .ToListAsync(cancellationToken))
    .Select(AssignmentPersistenceMapper.ToDomain)
    .ToList();

  public async Task<IReadOnlyList<TransactionCategoryAssignment>> GetActiveCategoryAssignmentsAsync(
    IReadOnlyCollection<Guid> transactionIds,
    CancellationToken cancellationToken = default
  ) => (await context.TransactionsCategory
      .AsNoTracking()
      .Where(item => transactionIds.Contains(item.TransactionId) && item.Deleted_at == null)
      .ToListAsync(cancellationToken))
    .Select(AssignmentPersistenceMapper.ToDomain)
    .ToList();

  public void Add(TransactionPersonAssignment assignment) =>
    context.TransactionsPerson.Add(AssignmentPersistenceMapper.ToModel(assignment));

  public void Update(TransactionPersonAssignment assignment)
  {
    var model = AssignmentPersistenceMapper.ToModel(assignment);
    var tracked = context.TransactionsPerson.Local.FirstOrDefault(item => item.Id == assignment.Id);
    if (tracked is null)
    {
      context.TransactionsPerson.Update(model);
      return;
    }

    context.Entry(tracked).CurrentValues.SetValues(model);
  }

  public void Add(TransactionCategoryAssignment assignment) =>
    context.TransactionsCategory.Add(AssignmentPersistenceMapper.ToModel(assignment));

  public void Update(TransactionCategoryAssignment assignment)
  {
    var model = AssignmentPersistenceMapper.ToModel(assignment);
    var tracked = context.TransactionsCategory.Local.FirstOrDefault(item => item.Id == assignment.Id);
    if (tracked is null)
    {
      context.TransactionsCategory.Update(model);
      return;
    }

    context.Entry(tracked).CurrentValues.SetValues(model);
  }
}
