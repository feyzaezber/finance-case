namespace Finance.Domain.Entities;

//müşteri bilgilerimizi tutan sınıf
public class Customer
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string FirstName { get; private set; } = default!;  // Ad
    public string LastName { get; private set; } = default!;   // Soyad
    public string Email { get; private set; } = default!;
    public string? Phone { get; private set; }                 // ? = boş olabilir
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }           // Son güncelleme (ilk başta boş)

    public List<Account> Accounts { get; private set; } = []; // Müşterinin hesapları

    private Customer() { } // Sadece EF Core için

    public Customer(string firstName, string lastName, string email, string? phone)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
    }

    // Müşteri bilgilerini güncelle
    public void Update(string firstName, string lastName, string email, string? phone)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        UpdatedAt = DateTime.UtcNow;
    }
}
