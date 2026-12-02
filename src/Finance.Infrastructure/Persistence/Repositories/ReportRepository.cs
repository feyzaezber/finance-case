using Finance.Application.Reports;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

public class ReportRepository(FinanceDbContext db) : IReportRepository
{
    public async Task<IReadOnlyList<TypeStatusStat>> GetTypeStatusStatsAsync(
        DateTime? from,
        DateTime? to,
        CancellationToken ct)
    {
        var query = db.Transactions.AsNoTracking().AsQueryable();

        if (from is { } f)
            query = query.Where(t => t.CreatedAt >= f);

        if (to is { } u)
            query = query.Where(t => t.CreatedAt <= u);

        return await query
            .GroupBy(t => new { t.Type, t.Status })
            .Select(g => new TypeStatusStat(
                g.Key.Type,
                g.Key.Status,
                g.Count(),
                g.Sum(t => t.Amount)))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AccountStat>> GetAccountStatsAsync(
        Guid accountId,
        DateTime? from,
        DateTime? to,
        CancellationToken ct)
    {
        var query = db.Transactions.AsNoTracking()
            .Where(t =>
                t.SourceAccountId == accountId ||
                t.DestinationAccountId == accountId);

        if (from is { } f)
            query = query.Where(t => t.CreatedAt >= f);

        if (to is { } u)
            query = query.Where(t => t.CreatedAt <= u);

        return await query
            .GroupBy(t => new
            {
                t.Type,
                t.Status,
                IsIncoming = t.DestinationAccountId == accountId
            })
            .Select(g => new AccountStat(
                g.Key.Type,
                g.Key.Status,
                g.Key.IsIncoming,
                g.Count(),
                g.Sum(t => t.Amount)))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<PeriodRow>> GetPeriodicAsync(
        string unit,
        DateTime? from,
        DateTime? to,
        CancellationToken ct)
    {
        return await db.Database.SqlQuery<PeriodRow>($"""
            SELECT date_trunc({unit}, "CreatedAt") AS "PeriodStart",
                   COALESCE(SUM("Amount") FILTER (WHERE "Type" = 'Deposit'), 0) AS "Deposits",
                   COALESCE(SUM("Amount") FILTER (WHERE "Type" = 'Withdrawal'), 0) AS "Withdrawals",
                   COALESCE(SUM("Amount") FILTER (WHERE "Type" = 'Transfer'), 0) AS "TransferVolume",
                   COUNT(*) AS "Count"
            FROM transactions
            WHERE "Status" = 'Completed'
              AND ({from}::timestamptz IS NULL OR "CreatedAt" >= {from}::timestamptz)
              AND ({to}::timestamptz IS NULL OR "CreatedAt" <= {to}::timestamptz)
            GROUP BY 1
            ORDER BY 1
            """).ToListAsync(ct);
    }
}
