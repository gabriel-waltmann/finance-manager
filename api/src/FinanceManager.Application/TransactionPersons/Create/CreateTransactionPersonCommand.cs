namespace FinanceManager.Application.TransactionPersons.Create;

public sealed record CreateTransactionPersonCommand(Guid PersonId, Guid TransactionId);
