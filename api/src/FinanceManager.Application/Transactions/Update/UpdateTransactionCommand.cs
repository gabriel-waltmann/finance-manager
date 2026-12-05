namespace FinanceManager.Application.Transactions.Update;

public sealed record UpdateTransactionCommand(Guid Id, DateTime Date, string Title, decimal Amount);
