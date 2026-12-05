using FinanceManager.Application.Transactions.Create;
using FinanceManager.Domain.Transactions;
using FinanceManager.Infrastructure.Persistence.Transactions;

namespace FinanceManager.Tests.Architecture;

public sealed class LayerDependencyTests
{
  [Fact]
  public void Domain_has_no_outward_layer_or_framework_dependencies()
  {
    var references = typeof(Transaction).Assembly.GetReferencedAssemblies()
      .Select(item => item.Name!)
      .ToHashSet();

    Assert.DoesNotContain("FinanceManager.Application", references);
    Assert.DoesNotContain("FinanceManager.Infrastructure", references);
    Assert.DoesNotContain("FinanceManager.Api", references);
    Assert.DoesNotContain(references, name => name.StartsWith("Microsoft.EntityFrameworkCore"));
    Assert.DoesNotContain(references, name => name.StartsWith("Microsoft.AspNetCore"));
  }

  [Fact]
  public void Application_depends_inward_only()
  {
    var references = typeof(CreateTransactionHandler).Assembly.GetReferencedAssemblies()
      .Select(item => item.Name!)
      .ToHashSet();

    Assert.Contains("FinanceManager.Domain", references);
    Assert.DoesNotContain("FinanceManager.Infrastructure", references);
    Assert.DoesNotContain("FinanceManager.Api", references);
    Assert.DoesNotContain(references, name => name.StartsWith("Microsoft.EntityFrameworkCore"));
    Assert.DoesNotContain(references, name => name.StartsWith("Microsoft.AspNetCore"));
  }

  [Fact]
  public void Infrastructure_does_not_reference_the_api_host()
  {
    var references = typeof(TransactionRepository).Assembly.GetReferencedAssemblies()
      .Select(item => item.Name!)
      .ToHashSet();

    Assert.Contains("FinanceManager.Application", references);
    Assert.Contains("FinanceManager.Domain", references);
    Assert.DoesNotContain("FinanceManager.Api", references);
  }
}
