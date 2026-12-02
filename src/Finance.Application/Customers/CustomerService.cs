using FluentValidation;
using Finance.Domain.Entities;
using Finance.Domain.Exceptions;

namespace Finance.Application.Customers;

public class CustomerService(
    //Bu sınıf, veritabanına doğrudan bağlanmıyor. Repository arayüzünü ve doğrulayıcıyı kullanıyor.
    ICustomerRepository repository,
    IValidator<SaveCustomerRequest> validator) : ICustomerService
{
    public async Task<CustomerResponse> CreateAsync(SaveCustomerRequest request, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);   // geçersizse ValidationException fırlatır
        await EnsureEmailIsUniqueAsync(request.Email, null, ct);

        var customer = new Customer(request.FirstName, request.LastName, request.Email, request.Phone);
        await repository.AddAsync(customer, ct);
        return ToResponse(customer);
    }

    public async Task<CustomerResponse> UpdateAsync(Guid id, SaveCustomerRequest request, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        var customer = await GetOrThrowAsync(id, ct);
        await EnsureEmailIsUniqueAsync(request.Email, id, ct);

        customer.Update(request.FirstName, request.LastName, request.Email, request.Phone);
        await repository.SaveChangesAsync(ct);
        return ToResponse(customer);
    }

    public async Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken ct)
        => ToResponse(await GetOrThrowAsync(id, ct));

    public async Task<IReadOnlyList<CustomerResponse>> ListAsync(int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);   // tek seferde en fazla 100 kayıt
        var customers = await repository.ListAsync(page, pageSize, ct);
        return customers.Select(ToResponse).ToList();
    }

    private async Task<Customer> GetOrThrowAsync(Guid id, CancellationToken ct)
        => await repository.GetByIdAsync(id, ct)
           ?? throw new NotFoundException($"{id} numaralı müşteri bulunamadı.");

    private async Task EnsureEmailIsUniqueAsync(string email, Guid? excludeId, CancellationToken ct)
    {
        if (await repository.EmailExistsAsync(email, excludeId, ct))
            throw new ConflictException("Bu e-posta adresi başka bir müşteriye ait.");
    }

    private static CustomerResponse ToResponse(Customer c) =>
        new(c.Id, c.FirstName, c.LastName, c.Email, c.Phone, c.IsActive, c.CreatedAt);
}
