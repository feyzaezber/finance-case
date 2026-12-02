
using Finance.Application.Accounts;
using Finance.Application.Transactions;
using Finance.Domain.Entities;
using Finance.Domain.Enums;
using Finance.Domain.Exceptions;
using Moq;
using Xunit;

namespace Finance.UnitTests;

public class TransactionServiceTests
{
    private readonly Mock<IAccountRepository> _accounts = new();
    private readonly Mock<ITransactionRepository> _transactions = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDbTransactionScope> _scope = new();
    private readonly TransactionService _service;

    public TransactionServiceTests()
    {
        _unitOfWork.Setup(u => u.BeginAsync(It.IsAny<CancellationToken>())).ReturnsAsync(_scope.Object);
        _service = new TransactionService(_accounts.Object, _transactions.Object, _unitOfWork.Object,
            new AccountAmountRequestValidator(), new TransferRequestValidator());
    }

    private Account GivenAccount(decimal balance, string currency = "TRY")
    {
        var account = new Account(Guid.NewGuid(), "TR" + Guid.NewGuid().ToString("N")[..16], currency);
        if (balance > 0) account.Deposit(balance);
        return account;
    }

    private void GivenLocked(params Account[] accounts)
        => _accounts.Setup(a => a.LockForUpdateAsync(It.IsAny<Guid[]>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(accounts);

    [Fact]
    public async Task Transfer_MovesMoneyAndCommits()
    {
        var source = GivenAccount(500m);
        var destination = GivenAccount(0m);
        GivenLocked(source, destination);

        var result = await _service.TransferAsync(new TransferRequest(source.Id, destination.Id, 200m), default);

        Assert.Equal(TransactionStatus.Completed, result.Status);
        Assert.Equal(300m, source.Balance);
        Assert.Equal(200m, destination.Balance);
        _scope.Verify(s => s.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Withdraw_WithInsufficientFunds_RecordsFailedTransactionAndDoesNotCommit()
    {
        var account = GivenAccount(100m);
        GivenLocked(account);

        await Assert.ThrowsAsync<InsufficientFundsException>(
            () => _service.WithdrawAsync(new AccountAmountRequest(account.Id, 500m), default));

        _scope.Verify(s => s.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        _transactions.Verify(t => t.Add(It.Is<Transaction>(x =>
            x.Status == TransactionStatus.Failed && x.FailureReason == "Yetersiz bakiye.")), Times.Once);
        _unitOfWork.Verify(u => u.ClearTracking(), Times.Once);
    }

    [Fact]
    public async Task Transfer_WithDifferentCurrencies_IsRejectedAndRecordedAsFailed()
    {
        var source = GivenAccount(500m, "TRY");
        var destination = GivenAccount(0m, "USD");
        GivenLocked(source, destination);

        await Assert.ThrowsAsync<DomainException>(
            () => _service.TransferAsync(new TransferRequest(source.Id, destination.Id, 100m), default));

        Assert.Equal(500m, source.Balance);
        _transactions.Verify(t => t.Add(It.Is<Transaction>(x => x.Status == TransactionStatus.Failed)), Times.Once);
    }

    [Fact]
    public async Task Deposit_ToUnknownAccount_ThrowsNotFoundWithoutFailureRecord()
    {
        GivenLocked();

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DepositAsync(new AccountAmountRequest(Guid.NewGuid(), 10m), default));

        _transactions.Verify(t => t.Add(It.IsAny<Transaction>()), Times.Never);
    }

    [Fact]
    public async Task Deposit_WithInvalidAmount_FailsValidationBeforeAnyLock()
    {
        await Assert.ThrowsAnyAsync<Exception>(
            () => _service.DepositAsync(new AccountAmountRequest(Guid.NewGuid(), -5m), default));

        _accounts.Verify(a => a.LockForUpdateAsync(It.IsAny<Guid[]>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}

