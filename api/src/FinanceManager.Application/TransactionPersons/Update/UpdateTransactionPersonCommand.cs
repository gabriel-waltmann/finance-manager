namespace FinanceManager.Application.TransactionPersons.Update;

public sealed record UpdateTransactionPersonCommand(Guid Id, Guid PersonId, Guid TransactionId);
