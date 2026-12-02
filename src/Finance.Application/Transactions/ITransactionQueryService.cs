using Finance.Application.Common;

namespace Finance.Application.Transactions;

public interface ITransactionQueryService
{
    Task<PagedResult<TransactionResponse>> GetAccountHistoryAsync(Guid accountId, TransactionFilter filter, CancellationToken ct);
    Task<TransactionResponse> GetByIdAsync(Guid id, CancellationToken ct);
}
