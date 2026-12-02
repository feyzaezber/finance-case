using Finance.Domain.Enums;

namespace Finance.Application.Reports;

public record TypeStatusStat(
    TransactionType Type,
    TransactionStatus Status,
    int Count,
    decimal Sum);

public record AccountStat(
    TransactionType Type,
    TransactionStatus Status,
    bool IsIncoming,
    int Count,
    decimal Sum);

public interface IReportRepository
{
    Task<IReadOnlyList<TypeStatusStat>> GetTypeStatusStatsAsync(
        DateTime? from,
        DateTime? to,
        CancellationToken ct);

    Task<IReadOnlyList<AccountStat>> GetAccountStatsAsync(
        Guid accountId,
        DateTime? from,
        DateTime? to,
        CancellationToken ct);

    Task<IReadOnlyList<PeriodRow>> GetPeriodicAsync(
        string unit,
        DateTime? from,
        DateTime? to,
        CancellationToken ct);
}
