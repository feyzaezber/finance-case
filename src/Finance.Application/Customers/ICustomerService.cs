namespace Finance.Application.Customers;

public interface ICustomerService
{
    Task<CustomerResponse> CreateAsync(SaveCustomerRequest request, CancellationToken ct); //Yeni müşteri oluşturur.
    Task<CustomerResponse> UpdateAsync(Guid id, SaveCustomerRequest request, CancellationToken ct); //Mevcut müşteriyi günceller.
    Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken ct); //	ID ile müşteri getirir.
    Task<IReadOnlyList<CustomerResponse>> ListAsync(int page, int pageSize, CancellationToken ct); //Müşterileri sayfalı listeler.
}

//Repository: Veritabanından müşteri getirir, ekler ve değişiklikleri kaydeder.
//Service: Müşteri oluşturulabilir mi, e-posta kullanılıyor mu, bilgiler geçerli mi gibi iş akışını yönetir.