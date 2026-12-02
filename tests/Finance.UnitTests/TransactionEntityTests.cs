
using Finance.Domain.Entities;
using Finance.Domain.Enums;
using Xunit;

namespace Finance.UnitTests;

public class TransactionEntityTests
{
    private static Transaction New() =>
        new(TransactionType.Deposit, null, Guid.NewGuid(), 10m, "TRY", null);

    [Fact]
    public void NewTransaction_StartsPendingWithReferenceNumber()
    {
        var t = New();
        Assert.Equal(TransactionStatus.Pending, t.Status);
        Assert.StartsWith("TRX-", t.ReferenceNumber);
    }

    [Fact]
    public void ReferenceNumbers_AreUnique()
    {
        var numbers = Enumerable.Range(0, 1000).Select(_ => New().ReferenceNumber);
        Assert.Equal(1000, numbers.Distinct().Count());
    }

    [Fact]
    public void MarkCompleted_SetsStatusAndCompletionTime()
    {
        var t = New();
        t.MarkCompleted();
        Assert.Equal(TransactionStatus.Completed, t.Status);
        Assert.NotNull(t.CompletedAt);
    }

    [Fact]
    public void MarkFailed_StoresReason()
    {
        var t = New();
        t.MarkFailed("Yetersiz bakiye.");
        Assert.Equal(TransactionStatus.Failed, t.Status);
        Assert.Equal("Yetersiz bakiye.", t.FailureReason);
    }
}

