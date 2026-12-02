using FluentValidation;
using Finance.Application.Accounts;
using Finance.Domain.Enums;
using Finance.Domain.Exceptions;

namespace Finance.Application.Reports;

public class ReportService(
    IReportRepository reports,
    IAccountRepository accounts) : IReportService
{
    public async Task<SummaryReport> GetSummaryAsync(
        DateTime? from,
        DateTime? to,
        CancellationToken ct)
    {
        var stats = await reports.GetTypeStatusStatsAsync(
            AsUtc(from), AsUtc(to), ct);

        decimal Sum(TransactionType type) => stats
            .Where(s => s.Type == type &&
                        s.Status == TransactionStatus.Completed)
            .Sum(s => s.Sum);

        var completed = stats
            .Where(s => s.Status == TransactionStatus.Completed)
            .Sum(s => s.Count);

        var failed = stats
            .Where(s => s.Status == TransactionStatus.Failed)
            .Sum(s => s.Count);

        var total = completed + failed;

        var rate = total == 0
            ? 0
            : Math.Round(completed * 100.0 / total, 2);

        return new SummaryReport(
            Sum(TransactionType.Deposit),
            Sum(TransactionType.Withdrawal),
            Sum(TransactionType.Transfer),
            completed,
            failed,
            rate);
    }

    public async Task<IReadOnlyList<PeriodRow>> GetPeriodicAsync(
        string period,
        DateTime? from,
        DateTime? to,
        CancellationToken ct)
    {
        var unit = period?.ToLowerInvariant() switch
        {
            "daily" => "day",
            "weekly" => "week",
            "monthly" => "month",
            _ => throw new ValidationException(
                "Dönem daily, weekly veya monthly olmalıdır.")
        };

        return await reports.GetPeriodicAsync(
            unit, AsUtc(from), AsUtc(to), ct);
    }

    public async Task<AccountMovementReport> GetAccountMovementAsync(
        Guid accountId,
        DateTime? from,
        DateTime? to,
        CancellationToken ct)
    {
        if (await accounts.GetByIdAsync(accountId, ct) is null)
        {
            throw new NotFoundException(
                $"{accountId} numaralı hesap bulunamadı.");
        }

        var stats = await reports.GetAccountStatsAsync(
            accountId, AsUtc(from), AsUtc(to), ct);

        var completed = stats
            .Where(s => s.Status == TransactionStatus.Completed)
            .ToList();

        var inflow = completed
            .Where(s => s.IsIncoming)
            .Sum(s => s.Sum);

        var outflow = completed
            .Where(s => !s.IsIncoming)
            .Sum(s => s.Sum);

        var failed = stats
            .Where(s => s.Status == TransactionStatus.Failed)
            .Sum(s => s.Count);

        return new AccountMovementReport(
            accountId,
            inflow,
            outflow,
            inflow - outflow,
            completed.Sum(s => s.Count),
            failed);
    }

    private static DateTime? AsUtc(DateTime? value)
        => value is null
            ? null
            : DateTime.SpecifyKind(value.Value, DateTimeKind.Utc);
}
