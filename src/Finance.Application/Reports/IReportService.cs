namespace Finance.Application.Reports;

public interface IReportService
{
    Task<SummaryReport> GetSummaryAsync(
        DateTime? from,
        DateTime? to,
        CancellationToken ct);

    Task<IReadOnlyList<PeriodRow>> GetPeriodicAsync(
        string period,
        DateTime? from,
        DateTime? to,
        CancellationToken ct);

    Task<AccountMovementReport> GetAccountMovementAsync(
        Guid accountId,
        DateTime? from,
        DateTime? to,
        CancellationToken ct);
}
