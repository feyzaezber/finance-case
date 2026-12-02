
using Finance.Domain.Entities;
using Finance.Domain.Exceptions;
using Xunit;

namespace Finance.UnitTests;

public class AccountTests
{
    private static Account NewAccount(decimal balance = 0)
    {
        var account = new Account(Guid.NewGuid(), "TR1234567890123456", "TRY");
        if (balance > 0) account.Deposit(balance);
        return account;
    }

    [Fact]
    public void Deposit_IncreasesBalance()
    {
        var account = NewAccount(100m);
        account.Deposit(50m);
        Assert.Equal(150m, account.Balance);
    }

    [Fact]
    public void Withdraw_DecreasesBalance()
    {
        var account = NewAccount(100m);
        account.Withdraw(30m);
        Assert.Equal(70m, account.Balance);
    }

    [Fact]
    public void Withdraw_WithInsufficientBalance_ThrowsAndKeepsBalance()
    {
        var account = NewAccount(100m);
        Assert.Throws<InsufficientFundsException>(() => account.Withdraw(100.01m));
        Assert.Equal(100m, account.Balance);
    }

    [Fact]
    public void Withdraw_ExactBalance_Succeeds()
    {
        var account = NewAccount(100m);
        account.Withdraw(100m);
        Assert.Equal(0m, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void NonPositiveAmount_IsRejected(double amount)
    {
        var account = NewAccount(100m);
        Assert.Throws<DomainException>(() => account.Deposit((decimal)amount));
        Assert.Throws<DomainException>(() => account.Withdraw((decimal)amount));
    }

    [Fact]
    public void PassiveAccount_RejectsOperations()
    {
        var account = NewAccount(100m);
        account.Deactivate();
        Assert.Throws<AccountNotActiveException>(() => account.Deposit(10m));
        Assert.Throws<AccountNotActiveException>(() => account.Withdraw(10m));
    }

    [Fact]
    public void ReactivatedAccount_AcceptsOperationsAgain()
    {
        var account = NewAccount(100m);
        account.Deactivate();
        account.Activate();
        account.Deposit(10m);
        Assert.Equal(110m, account.Balance);
    }
}

