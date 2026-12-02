
namespace Finance.Application.Accounts;

public interface IAccountService
{
    Task<AccountResponse> CreateAsync(
        CreateAccountRequest request,
        CancellationToken ct);

    Task<AccountResponse> GetByIdAsync(
        Guid id,
        CancellationToken ct);

    Task<IReadOnlyList<AccountResponse>> ListByCustomerAsync(
        Guid customerId,
        CancellationToken ct);

    Task<AccountResponse> ActivateAsync(
        Guid id,
        CancellationToken ct);

    Task<AccountResponse> DeactivateAsync(
        Guid id,
        CancellationToken ct);
}

