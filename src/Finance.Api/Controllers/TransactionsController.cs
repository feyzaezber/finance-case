using Finance.Application.Transactions;
using Microsoft.AspNetCore.Mvc;
using Finance.Application.Common;

namespace Finance.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController(
    ITransactionService service,
    ITransactionQueryService queryService) : ControllerBase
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

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TransactionResponse>> GetById(
    Guid id, CancellationToken ct)
    => await queryService.GetByIdAsync(id, ct);

    // Hesap bazlı işlem geçmişi
    [HttpGet("/api/accounts/{accountId:guid}/transactions")]
    public async Task<ActionResult<PagedResult<TransactionResponse>>> GetAccountHistory(
        Guid accountId, [FromQuery] TransactionFilter filter, CancellationToken ct)
        => Ok(await queryService.GetAccountHistoryAsync(accountId, filter, ct));
}
