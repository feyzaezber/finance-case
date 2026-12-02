using FluentValidation;
using Finance.Domain.Entities;
using Finance.Domain.Exceptions;

namespace Finance.Application.Accounts;

public class AccountService(
    IAccountRepository repository,
    IValidator<CreateAccountRequest> validator) : IAccountService
{
    public async Task<AccountResponse> CreateAsync(CreateAccountRequest request, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        if (!await repository.CustomerExistsAsync(request.CustomerId, ct))
            throw new NotFoundException($"{request.CustomerId} numaralı müşteri bulunamadı.");

        var account = new Account(request.CustomerId, GenerateAccountNumber(), request.Currency);
        await repository.AddAsync(account, ct);
        return ToResponse(account);
    }

    public async Task<AccountResponse> GetByIdAsync(Guid id, CancellationToken ct)
        => ToResponse(await GetOrThrowAsync(id, ct));

    public async Task<IReadOnlyList<AccountResponse>> ListByCustomerAsync(Guid customerId, CancellationToken ct)
        => (await repository.ListByCustomerAsync(customerId, ct)).Select(ToResponse).ToList();

    public async Task<AccountResponse> ActivateAsync(Guid id, CancellationToken ct)
    {
        var account = await GetOrThrowAsync(id, ct);
        account.Activate();
        await repository.SaveChangesAsync(ct);
        return ToResponse(account);
    }

    public async Task<AccountResponse> DeactivateAsync(Guid id, CancellationToken ct)
    {
        var account = await GetOrThrowAsync(id, ct);
        account.Deactivate();
        await repository.SaveChangesAsync(ct);
        return ToResponse(account);
    }

    private async Task<Account> GetOrThrowAsync(Guid id, CancellationToken ct)
        => await repository.GetByIdAsync(id, ct)
           ?? throw new NotFoundException($"{id} numaralı hesap bulunamadı.");

    // Örnek: TR + 16 haneli rastgele sayı. Çakışırsa unique indeks engeller.
    private static string GenerateAccountNumber()
        => "TR" + Random.Shared.NextInt64(1_000_000_000_000_000, 9_999_999_999_999_999).ToString();

    private static AccountResponse ToResponse(Account a)
        => new(a.Id, a.CustomerId, a.AccountNumber, a.Currency, a.Balance, a.Status, a.CreatedAt);
}
