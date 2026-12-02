namespace Finance.Application.Transactions;

public interface IUnitOfWork
{
    Task<IDbTransactionScope> BeginAsync(CancellationToken ct); //Veritabanında yeni bir transaction başlatır. Birden fazla veritabanı işlemini tek bir bütün hâlinde yönetmemizi sağlar.

    Task SaveChangesAsync(CancellationToken ct);

    void ClearTracking();
}

public interface IDbTransactionScope : IAsyncDisposable
{
    Task CommitAsync(CancellationToken ct);
}

