using Finance.Application.Transactions;
using Microsoft.EntityFrameworkCore.Storage;

namespace Finance.Infrastructure.Persistence;

public class UnitOfWork(FinanceDbContext db) : IUnitOfWork
{
    public async Task<IDbTransactionScope> BeginAsync(CancellationToken ct)
        => new DbTransactionScope(await db.Database.BeginTransactionAsync(ct));

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    public void ClearTracking() => db.ChangeTracker.Clear();

    private sealed class DbTransactionScope(IDbContextTransaction transaction) : IDbTransactionScope
    {
        public Task CommitAsync(CancellationToken ct) => transaction.CommitAsync(ct);
        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
