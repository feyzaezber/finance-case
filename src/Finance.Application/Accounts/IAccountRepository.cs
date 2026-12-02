using Finance.Domain.Entities;

namespace Finance.Application.Accounts;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(Guid id, CancellationToken ct); //ID üzerinden hesap bulur.
    Task<IReadOnlyList<Account>> ListByCustomerAsync(Guid customerId, CancellationToken ct);

    Task<IReadOnlyList<Account>> LockForUpdateAsync(
        Guid[] ids,
        CancellationToken ct);

    Task<bool> CustomerExistsAsync(Guid customerId, CancellationToken ct);
    Task AddAsync(Account account, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
