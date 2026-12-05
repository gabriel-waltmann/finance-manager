using FinanceManager.Domain.Transactions;

namespace FinanceManager.Tests.Domain;

public sealed class TransactionDomainTests
{
  [Fact]
  public void Transaction_owns_update_and_soft_delete_state_changes()
  {
    var createdAt = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
    var updatedAt = createdAt.AddHours(1);
    var deletedAt = createdAt.AddHours(2);
    var transaction = Transaction.Create(Guid.NewGuid(), createdAt, "Original", -10, createdAt);

    transaction.Update(updatedAt, "Updated", -20, updatedAt);
    transaction.Delete(deletedAt);

    Assert.Equal("Updated", transaction.Title);
    Assert.Equal(-20, transaction.Amount);
    Assert.Equal(updatedAt, transaction.UpdatedAt);
    Assert.Equal(deletedAt, transaction.DeletedAt);
  }

  [Fact]
  public void Assignment_changes_are_idempotent()
  {
    var now = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
    var transactionId = Guid.NewGuid();
    var personId = Guid.NewGuid();
    var person = TransactionPersonAssignment.Create(Guid.NewGuid(), personId, transactionId, now);
    var category = TransactionCategoryAssignment.Create(
      Guid.NewGuid(),
      transactionId,
      Guid.NewGuid(),
      now
    );

    Assert.False(person.Reassign(personId, transactionId, now.AddMinutes(1)));
    Assert.True(person.Delete(now.AddMinutes(2)));
    Assert.False(person.Delete(now.AddMinutes(3)));
    Assert.True(category.Delete(now.AddMinutes(2)));
    Assert.False(category.Delete(now.AddMinutes(3)));
  }
}
