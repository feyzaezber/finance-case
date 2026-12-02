using Finance.Application.Reports;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(IReportService service) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<SummaryReport>> Summary(
        DateTime? from,
        DateTime? to,
        CancellationToken ct)
        => await service.GetSummaryAsync(from, to, ct);

    [HttpGet("periodic")]
    public async Task<ActionResult<IReadOnlyList<PeriodRow>>> Periodic(
        string period = "daily",
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken ct = default)
        => Ok(await service.GetPeriodicAsync(period, from, to, ct));

    [HttpGet("accounts/{accountId:guid}")]
    public async Task<ActionResult<AccountMovementReport>> AccountMovement(
        Guid accountId,
        DateTime? from,
        DateTime? to,
        CancellationToken ct)
        => await service.GetAccountMovementAsync(accountId, from, to, ct);
}
