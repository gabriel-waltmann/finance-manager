namespace FinanceManager.Tests.Application.Fakes;

public sealed class FixedTimeProvider(DateTimeOffset value) : TimeProvider
{
  public override DateTimeOffset GetUtcNow() => value;
}
