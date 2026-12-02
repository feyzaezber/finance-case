using Finance.Domain.Entities;
using Finance.Application.Common;

namespace Finance.Application.Transactions;

public interface ITransactionRepository
{
    void Add(Transaction transaction);

    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<PagedResult<Transaction>> SearchByAccountAsync(Guid accountId, TransactionFilter filter, CancellationToken ct);
}
//Neden yalnızca Add metodu var?
//Çünkü kayıt işleminin veritabanına gerçekten yazılması ve transaction yönetimi ayrı bir IUnitOfWork üzerinden yapılacak. Böylece sorumlulukları birbirinden ayırıyoruz.