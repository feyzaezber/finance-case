namespace Finance.Application.Transactions;

public interface ITransactionService
{
    Task<TransactionResponse> DepositAsync(
        AccountAmountRequest request,
        CancellationToken ct);

    Task<TransactionResponse> WithdrawAsync(
        AccountAmountRequest request,
        CancellationToken ct);

    Task<TransactionResponse> TransferAsync(
        TransferRequest request,
        CancellationToken ct);
}

