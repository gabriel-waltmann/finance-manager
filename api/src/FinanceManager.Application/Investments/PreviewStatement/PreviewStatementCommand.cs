namespace FinanceManager.Application.Investments.PreviewStatement;

public sealed record PreviewStatementCommand(string FileName, byte[] Content);
