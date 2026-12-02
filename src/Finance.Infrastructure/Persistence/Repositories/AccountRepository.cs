using Finance.Application.Accounts;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

public class AccountRepository(FinanceDbContext db) : IAccountRepository
{
    public Task<Account?> GetByIdAsync(Guid id, CancellationToken ct)
        => db.Accounts.FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Account>> ListByCustomerAsync(Guid customerId, CancellationToken ct)
        => await db.Accounts.AsNoTracking()
            .Where(a => a.CustomerId == customerId)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync(ct);

    public Task<bool> CustomerExistsAsync(Guid customerId, CancellationToken ct)
        => db.Customers.AnyAsync(c => c.Id == customerId, ct);

    public async Task AddAsync(Account account, CancellationToken ct)
    {
        db.Accounts.Add(account);
        await db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);


    public async Task<IReadOnlyList<Account>> LockForUpdateAsync(
        Guid[] ids,
        CancellationToken ct)
        => await db.Accounts
            .FromSql($"""SELECT * FROM accounts WHERE "Id" = ANY({ids}) ORDER BY "Id" FOR UPDATE""")
            .ToListAsync(ct);

}
