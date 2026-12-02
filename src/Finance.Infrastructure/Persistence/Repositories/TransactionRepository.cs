using Finance.Application.Common;
using Finance.Application.Transactions;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

public class TransactionRepository(FinanceDbContext db) : ITransactionRepository
{
    public void Add(Transaction transaction) => db.Transactions.Add(transaction);

    public Task<Transaction?> GetByIdAsync(Guid id, CancellationToken ct)
        => db.Transactions.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<PagedResult<Transaction>> SearchByAccountAsync(
        Guid accountId, TransactionFilter f, CancellationToken ct)
    {
        // Hesabın hem gönderen hem alıcı olduğu işlemler
        var query = db.Transactions.AsNoTracking()
            .Where(t => t.SourceAccountId == accountId || t.DestinationAccountId == accountId);

        if (f.From is { } from) query = query.Where(t => t.CreatedAt >= from);
        if (f.To is { } to) query = query.Where(t => t.CreatedAt <= to);
        if (f.Type is { } type) query = query.Where(t => t.Type == type);
        if (f.MinAmount is { } min) query = query.Where(t => t.Amount >= min);
        if (f.MaxAmount is { } max) query = query.Where(t => t.Amount <= max);

        var total = await query.CountAsync(ct);
        var items = await ApplySorting(query, f)
            .Skip((f.Page - 1) * f.PageSize).Take(f.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Transaction>(items, f.Page, f.PageSize, total);
    }

    // Sıralama alanları beyaz listeden gelir (doğrulandı); ThenBy(Id) sayfalar arası sırayı sabitler
    private static IQueryable<Transaction> ApplySorting(IQueryable<Transaction> query, TransactionFilter f)
    {
        var desc = f.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var byAmount = f.SortBy.Equals("amount", StringComparison.OrdinalIgnoreCase);

        return (byAmount, desc) switch
        {
            (true, true) => query.OrderByDescending(t => t.Amount).ThenByDescending(t => t.Id),
            (true, false) => query.OrderBy(t => t.Amount).ThenBy(t => t.Id),
            (false, true) => query.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id),
            (false, false) => query.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id)
        };
    }
}

