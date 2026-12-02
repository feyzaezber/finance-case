using Finance.Application.Accounts;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountsController(IAccountService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AccountResponse>> Create(CreateAccountRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AccountResponse>> GetById(Guid id, CancellationToken ct)
        => await service.GetByIdAsync(id, ct);

    [HttpGet("by-customer/{customerId:guid}")]
    public async Task<ActionResult<IReadOnlyList<AccountResponse>>> ListByCustomer(Guid customerId, CancellationToken ct)
        => Ok(await service.ListByCustomerAsync(customerId, ct));

    [HttpPost("{id:guid}/activate")]
    public async Task<ActionResult<AccountResponse>> Activate(Guid id, CancellationToken ct)
        => await service.ActivateAsync(id, ct);

    [HttpPost("{id:guid}/deactivate")]
    public async Task<ActionResult<AccountResponse>> Deactivate(Guid id, CancellationToken ct)
        => await service.DeactivateAsync(id, ct);
}