
using FluentValidation;
using Finance.Application.Accounts;
using Finance.Domain.Entities;
using Finance.Domain.Enums;
using Finance.Domain.Exceptions;

namespace Finance.Application.Transactions;

public class TransactionService(
    IAccountRepository accounts,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork,
    IValidator<AccountAmountRequest> amountValidator,
    IValidator<TransferRequest> transferValidator) : ITransactionService
{
    public async Task<TransactionResponse> DepositAsync(
        AccountAmountRequest request, CancellationToken ct)
    {
        await amountValidator.ValidateAndThrowAsync(request, ct);

        return await ExecuteAsync(
            TransactionType.Deposit,
            null,
            request.AccountId,
            request.Amount,
            ct);
    }

    public async Task<TransactionResponse> WithdrawAsync(
        AccountAmountRequest request, CancellationToken ct)
    {
        await amountValidator.ValidateAndThrowAsync(request, ct);

        return await ExecuteAsync(
            TransactionType.Withdrawal,
            request.AccountId,
            null,
            request.Amount,
            ct);
    }

    public async Task<TransactionResponse> TransferAsync(
        TransferRequest request, CancellationToken ct)
    {
        await transferValidator.ValidateAndThrowAsync(request, ct);

        return await ExecuteAsync(
            TransactionType.Transfer,
            request.SourceAccountId,
            request.DestinationAccountId,
            request.Amount,
            ct);
    }

    private async Task<TransactionResponse> ExecuteAsync(
        TransactionType type,
        Guid? sourceId,
        Guid? destinationId,
        decimal amount,
        CancellationToken ct)
    {
        string? currency = null;

        try
        {
            await using var scope = await unitOfWork.BeginAsync(ct);

            var ids = new[] { sourceId, destinationId }
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .Distinct()
                .ToArray();

            var locked = await accounts.LockForUpdateAsync(ids, ct);

            var source = sourceId is null
                ? null
                : Find(locked, sourceId.Value);

            var destination = destinationId is null
                ? null
                : Find(locked, destinationId.Value);

            currency = (source ?? destination)!.Currency;

            if (source is not null &&
                destination is not null &&
                source.Currency != destination.Currency)
            {
                throw new DomainException(
                    "Hesapların para birimleri farklı, transfer yapılamaz.");
            }

            var transaction = new Transaction(
                type, sourceId, destinationId, amount, currency, null);

            source?.Withdraw(amount);
            destination?.Deposit(amount);

            transaction.MarkCompleted();

            transactions.Add(transaction);

            await unitOfWork.SaveChangesAsync(ct);
            await scope.CommitAsync(ct);

            return transaction.ToResponse();
        }
        catch (DomainException ex)
            when (ex is not NotFoundException && currency is not null)
        {
            await RecordFailureAsync(
                type, sourceId, destinationId, amount, currency, ex.Message, ct);

            throw;
        }
    }

    private async Task RecordFailureAsync(
        TransactionType type,
        Guid? sourceId,
        Guid? destinationId,
        decimal amount,
        string currency,
        string reason,
        CancellationToken ct)
    {
        unitOfWork.ClearTracking();

        var failed = new Transaction(
            type, sourceId, destinationId, amount, currency, null);

        failed.MarkFailed(reason);

        transactions.Add(failed);

        await unitOfWork.SaveChangesAsync(ct);
    }

    private static Account Find(
        IReadOnlyList<Account> locked, Guid id)
        => locked.FirstOrDefault(a => a.Id == id)
           ?? throw new NotFoundException(
               $"{id} numaralı hesap bulunamadı.");

    private static TransactionResponse ToResponse(Transaction t) => new(
        t.Id,
        t.ReferenceNumber,
        t.Type,
        t.Status,
        t.SourceAccountId,
        t.DestinationAccountId,
        t.Amount,
        t.Currency,
        t.FailureReason,
        t.CreatedAt,
        t.CompletedAt);
}
