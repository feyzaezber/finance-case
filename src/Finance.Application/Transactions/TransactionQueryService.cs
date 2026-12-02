using FluentValidation;
using Finance.Application.Accounts;
using Finance.Application.Common;
using Finance.Domain.Exceptions;

namespace Finance.Application.Transactions;

public class TransactionQueryService(
    IAccountRepository accounts,
    ITransactionRepository transactions,
    IValidator<TransactionFilter> validator) : ITransactionQueryService
{
    public async Task<PagedResult<TransactionResponse>> GetAccountHistoryAsync(
        Guid accountId, TransactionFilter filter, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(filter, ct);

        if (await accounts.GetByIdAsync(accountId, ct) is null)
            throw new NotFoundException($"{accountId} numaralı hesap bulunamadı.");

        var page = await transactions.SearchByAccountAsync(accountId, filter, ct);
        return new PagedResult<TransactionResponse>(
            page.Items.Select(t => t.ToResponse()).ToList(), page.Page, page.PageSize, page.TotalCount);
    }

    public async Task<TransactionResponse> GetByIdAsync(Guid id, CancellationToken ct)
        => (await transactions.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"{id} numaralı işlem bulunamadı.")).ToResponse();
}
