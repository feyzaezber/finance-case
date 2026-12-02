using Finance.Application.Customers;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

public class CustomerRepository(FinanceDbContext db) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct)
        => db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> EmailExistsAsync(string email, Guid? excludeCustomerId, CancellationToken ct)
        => db.Customers.AnyAsync(c => c.Email == email && c.Id != excludeCustomerId, ct);

    public async Task<IReadOnlyList<Customer>> ListAsync(int page, int pageSize, CancellationToken ct)
        => await db.Customers.AsNoTracking()          // sadece okuma, takip maliyeti yok
            .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)   // sayfalamada sıra sabit olmalı
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

    public async Task AddAsync(Customer customer, CancellationToken ct)
    {
        db.Customers.Add(customer);
        await db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
