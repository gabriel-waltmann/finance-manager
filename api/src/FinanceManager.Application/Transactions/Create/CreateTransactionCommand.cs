namespace FinanceManager.Application.Transactions.Create;

public sealed record CreateTransactionCommand(DateTime Date, string Title, decimal Amount);
