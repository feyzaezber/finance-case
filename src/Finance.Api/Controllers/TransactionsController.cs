using Finance.Application.Transactions;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController(ITransactionService service) : ControllerBase
{
    [HttpPost("deposit")]
    public async Task<ActionResult<TransactionResponse>> Deposit(AccountAmountRequest request, CancellationToken ct)
        => await service.DepositAsync(request, ct);

    [HttpPost("withdraw")]
    public async Task<ActionResult<TransactionResponse>> Withdraw(AccountAmountRequest request, CancellationToken ct)
        => await service.WithdrawAsync(request, ct);

    [HttpPost("transfer")]
    public async Task<ActionResult<TransactionResponse>> Transfer(TransferRequest request, CancellationToken ct)
        => await service.TransferAsync(request, ct);
}
