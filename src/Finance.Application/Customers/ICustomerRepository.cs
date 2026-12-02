using Finance.Domain.Entities;

namespace Finance.Application.Customers;

//ICustomerRepository yalnızca ne yapılacağını tanımlar.
public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct); //ID ile müşteri bulur.
    Task<bool> EmailExistsAsync(string email, Guid? excludeCustomerId, CancellationToken ct); //E-posta başka bir müşteride kayıtlı mı kontrol eder.
    Task<IReadOnlyList<Customer>> ListAsync(int page, int pageSize, CancellationToken ct); //Müşterileri sayfalı şekilde listeler.
    Task AddAsync(Customer customer, CancellationToken ct); //Yeni müşteriyi ekler.
    Task SaveChangesAsync(CancellationToken ct); //	Değişiklikleri veritabanına kaydeder.
}