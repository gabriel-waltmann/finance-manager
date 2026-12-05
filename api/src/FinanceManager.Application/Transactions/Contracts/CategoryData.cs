namespace FinanceManager.Application.Transactions.Contracts;

public sealed record CategoryData(
  Guid Id,
  string Title,
  string? Description,
  DateTime CreatedAt,
  DateTime? UpdatedAt,
  DateTime? DeletedAt
);
