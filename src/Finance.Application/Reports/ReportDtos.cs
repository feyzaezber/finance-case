namespace Finance.Application.Reports;

public record SummaryReport(
    decimal TotalDeposits,
    decimal TotalWithdrawals,
    decimal TotalTransferVolume,
    int CompletedCount,
    int FailedCount,
    double SuccessRatePercent);

public record AccountMovementReport(
    Guid AccountId,
    decimal TotalInflow,
    decimal TotalOutflow,
    decimal NetMovement,
    int CompletedCount,
    int FailedCount);

public class PeriodRow
{
    public DateTime PeriodStart { get; set; }
    public decimal Deposits { get; set; }
    public decimal Withdrawals { get; set; }
    public decimal TransferVolume { get; set; }
    public long Count { get; set; }
}
