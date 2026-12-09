namespace FinanceManager.Application.Investments.Contracts;

public sealed record WalletItemData(InvestmentData Investment, InvestmentPositionData? LatestPosition);
