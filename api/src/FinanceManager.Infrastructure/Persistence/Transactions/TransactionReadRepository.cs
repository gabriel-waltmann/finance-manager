using api.Models.Category;
using api.Models.Database;
using api.Models.Person;
using api.Models.Transaction;
using api.Models.TransactionCategory;
using api.Models.TransactionPerson;
using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Transactions.Contracts;
using FinanceManager.Application.Transactions.List;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Infrastructure.Persistence.Transactions;

public sealed class TransactionReadRepository(DatabaseContext context) : ITransactionReadRepository
{
  public async Task<TransactionDetails?> GetDetailsAsync(
    Guid id,
    CancellationToken cancellationToken = default
  )
  {
    var transaction = await context.Transactions
      .AsNoTracking()
      .FirstOrDefaultAsync(item => item.Id == id && item.Deleted_at == null, cancellationToken);
    if (transaction is null)
    {
      return null;
    }

    var personAssignment = await context.TransactionsPerson
      .AsNoTracking()
      .Where(item => item.TransactionId == id && item.Deleted_at == null)
      .OrderByDescending(item => item.Created_at)
      .FirstOrDefaultAsync(cancellationToken);
    var person = personAssignment is null
      ? null
      : await context.Persons.AsNoTracking().FirstOrDefaultAsync(item =>
        item.Id == personAssignment.PersonId && item.Deleted_at == null,
        cancellationToken
      );
    var categoryAssignments = await context.TransactionsCategory
      .AsNoTracking()
      .Where(item => item.TransactionId == id && item.Deleted_at == null)
      .OrderBy(item => item.Created_at)
      .ToListAsync(cancellationToken);
    var categoryIds = categoryAssignments.Select(item => item.CategoryId).Distinct().ToList();
    var categories = await context.Categories
      .AsNoTracking()
      .Where(item => categoryIds.Contains(item.Id) && item.Deleted_at == null)
      .OrderBy(item => item.Title)
      .ThenBy(item => item.Id)
      .ToListAsync(cancellationToken);

    return MapDetails(transaction, personAssignment, person, categoryAssignments, categories);
  }

  public async Task<PagedTransactions> ListAsync(
    ListTransactionsQuery request,
    CancellationToken cancellationToken = default
  )
  {
    var withDeleted = request.Filter.WithDeleted;
    var query = ApplyFilters(
      context.Transactions.AsNoTracking().Where(item => withDeleted || item.Deleted_at == null),
      request.Filter
    );

    if (!string.IsNullOrWhiteSpace(request.Search))
    {
      var searchPattern = $"%{EscapeLikePattern(request.Search)}%";
      query = query.Where(transaction =>
        EF.Functions.ILike(transaction.Title, searchPattern, "\\") ||
        context.TransactionsPerson.Any(link =>
          link.TransactionId == transaction.Id &&
          (withDeleted || link.Deleted_at == null) &&
          context.Persons.Any(person =>
            person.Id == link.PersonId &&
            (withDeleted || person.Deleted_at == null) &&
            EF.Functions.ILike(person.Name, searchPattern, "\\")
          )
        ) ||
        context.TransactionsCategory.Any(link =>
          link.TransactionId == transaction.Id &&
          (withDeleted || link.Deleted_at == null) &&
          context.Categories.Any(category =>
            category.Id == link.CategoryId &&
            (withDeleted || category.Deleted_at == null) &&
            EF.Functions.ILike(category.Title, searchPattern, "\\")
          )
        )
      );
    }

    var total = await query.CountAsync(cancellationToken);
    var totalPages = total == 0 ? 0 : (int)Math.Ceiling(total / (double)request.Limit);
    var ordered = request.Order == "asc"
      ? query.OrderBy(item => item.Date).ThenBy(item => item.Created_at)
      : query.OrderByDescending(item => item.Date).ThenByDescending(item => item.Created_at);
    var transactions = await ordered
      .Skip((request.Page - 1) * request.Limit)
      .Take(request.Limit)
      .ToListAsync(cancellationToken);
    var transactionIds = transactions.Select(item => item.Id).ToList();

    var personAssignments = await context.TransactionsPerson
      .AsNoTracking()
      .Where(item =>
        transactionIds.Contains(item.TransactionId) &&
        (withDeleted || item.Deleted_at == null)
      )
      .OrderBy(item => item.Deleted_at == null ? 0 : 1)
      .ThenByDescending(item => item.Created_at)
      .ToListAsync(cancellationToken);
    var personAssignmentByTransactionId = personAssignments
      .GroupBy(item => item.TransactionId)
      .ToDictionary(group => group.Key, group => group.First());
    var personIds = personAssignments.Select(item => item.PersonId).Distinct().ToList();
    var persons = await context.Persons
      .AsNoTracking()
      .Where(item => personIds.Contains(item.Id) && (withDeleted || item.Deleted_at == null))
      .ToListAsync(cancellationToken);
    var personById = persons.ToDictionary(item => item.Id);

    var categoryAssignments = await context.TransactionsCategory
      .AsNoTracking()
      .Where(item =>
        transactionIds.Contains(item.TransactionId) &&
        (withDeleted || item.Deleted_at == null)
      )
      .OrderBy(item => item.Deleted_at == null ? 0 : 1)
      .ThenBy(item => item.Created_at)
      .ToListAsync(cancellationToken);
    var categoriesByTransactionId = categoryAssignments
      .GroupBy(item => item.TransactionId)
      .ToDictionary(group => group.Key, group => group.ToList());
    var categoryIds = categoryAssignments.Select(item => item.CategoryId).Distinct().ToList();
    var categories = await context.Categories
      .AsNoTracking()
      .Where(item => categoryIds.Contains(item.Id) && (withDeleted || item.Deleted_at == null))
      .ToListAsync(cancellationToken);
    var categoryById = categories.ToDictionary(item => item.Id);

    var details = transactions.Select(transaction =>
    {
      var personAssignment = personAssignmentByTransactionId.GetValueOrDefault(transaction.Id);
      var person = personAssignment is null
        ? null
        : personById.GetValueOrDefault(personAssignment.PersonId);
      var links = categoriesByTransactionId.GetValueOrDefault(transaction.Id, []);
      var linkedCategories = links
        .Select(link => categoryById.GetValueOrDefault(link.CategoryId))
        .Where(item => item is not null)
        .DistinctBy(item => item!.Id)
        .OrderBy(item => item!.Title)
        .Select(item => item!)
        .ToList();
      return MapDetails(transaction, personAssignment, person, links, linkedCategories);
    }).ToList();

    return new PagedTransactions(details, request.Page, request.Limit, total, totalPages);
  }

  public async Task<IReadOnlyList<Guid>> FindIdsAsync(
    TransactionFilter filter,
    CancellationToken cancellationToken = default
  ) => await ApplyFilters(
      context.Transactions.AsNoTracking().Where(item => item.Deleted_at == null),
      filter with { WithDeleted = false }
    )
    .Select(item => item.Id)
    .ToListAsync(cancellationToken);

  private IQueryable<TransactionModel> ApplyFilters(
    IQueryable<TransactionModel> query,
    TransactionFilter filter
  )
  {
    if (!string.IsNullOrWhiteSpace(filter.Title))
    {
      var titlePattern = $"%{EscapeLikePattern(filter.Title)}%";
      query = query.Where(item => EF.Functions.ILike(item.Title, titlePattern, "\\"));
    }

    if (filter.StartDate.HasValue)
    {
      var startDate = filter.StartDate.Value.Date;
      query = query.Where(item => item.Date >= startDate);
    }

    if (filter.EndDate.HasValue)
    {
      var nextEndDate = filter.EndDate.Value.Date.AddDays(1);
      query = query.Where(item => item.Date < nextEndDate);
    }

    if (filter.PersonId.HasValue)
    {
      query = query.Where(transaction => context.TransactionsPerson.Any(link =>
        link.TransactionId == transaction.Id &&
        link.Deleted_at == null &&
        link.PersonId == filter.PersonId.Value &&
        (filter.WithDeleted || context.Persons.Any(person =>
          person.Id == link.PersonId && person.Deleted_at == null
        ))
      ));
    }
    else if (filter.Unassigned)
    {
      query = query.Where(transaction => !context.TransactionsPerson.Any(link =>
        link.TransactionId == transaction.Id && link.Deleted_at == null
      ));
    }

    var requestedCategoryIds = filter.CategoryIds.ToList();
    if (requestedCategoryIds.Count > 0)
    {
      query = query.Where(transaction => context.TransactionsCategory
        .Where(link =>
          link.TransactionId == transaction.Id &&
          link.Deleted_at == null &&
          requestedCategoryIds.Contains(link.CategoryId) &&
          (filter.WithDeleted || context.Categories.Any(category =>
            category.Id == link.CategoryId && category.Deleted_at == null
          ))
        )
        .Select(link => link.CategoryId)
        .Distinct()
        .Count() == requestedCategoryIds.Count);
    }
    else if (filter.Uncategorized)
    {
      query = query.Where(transaction => !context.TransactionsCategory.Any(link =>
        link.TransactionId == transaction.Id &&
        link.Deleted_at == null &&
        context.Categories.Any(category =>
          category.Id == link.CategoryId &&
          (filter.WithDeleted || category.Deleted_at == null)
        )
      ));
    }

    return query;
  }

  private static TransactionDetails MapDetails(
    TransactionModel transaction,
    TransactionPersonModel? personAssignment,
    PersonModel? person,
    IReadOnlyCollection<TransactionCategoryModel> categoryAssignments,
    IReadOnlyCollection<CategoryModel> categories
  ) => new(
    new TransactionData(
      transaction.Id,
      transaction.Date,
      transaction.Title,
      transaction.Amount,
      transaction.Created_at,
      transaction.Updated_at,
      transaction.Deleted_at
    ),
    personAssignment is null ? null : new TransactionPersonData(
      personAssignment.Id,
      personAssignment.PersonId,
      personAssignment.TransactionId,
      personAssignment.Created_at,
      personAssignment.Updated_at,
      personAssignment.Deleted_at
    ),
    person is null ? null : new PersonData(
      person.Id,
      person.Name,
      person.Email,
      person.PhoneNumber,
      person.Created_at,
      person.Updated_at,
      person.Deleted_at
    ),
    categoryAssignments.Select(item => new TransactionCategoryData(
      item.Id,
      item.TransactionId,
      item.CategoryId,
      item.Created_at,
      item.Updated_at,
      item.Deleted_at
    )).ToList(),
    categories.Select(item => new CategoryData(
      item.Id,
      item.Title,
      item.Description,
      item.Created_at,
      item.Updated_at,
      item.Deleted_at
    )).ToList()
  );

  private static string EscapeLikePattern(string value) => value
    .Replace("\\", "\\\\")
    .Replace("%", "\\%")
    .Replace("_", "\\_");
}
