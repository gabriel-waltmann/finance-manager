namespace FinanceManager.Application.Transactions.Contracts;

public sealed record PersonData(
  Guid Id,
  string Name,
  string Email,
  string PhoneNumber,
  DateTime CreatedAt,
  DateTime? UpdatedAt,
  DateTime? DeletedAt
);
