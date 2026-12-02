namespace Finance.Application.Customers;

// DTO = Data Transfer Object. API'ye giren/çıkan veriyi entity'den ayırır.
// Böylece entity'nin iç yapısı dışarı sızmaz.

// API'ye gelen müşteri kayıt ve güncelleme verisi
public record SaveCustomerRequest(
    string FirstName, 
    string LastName, 
    string Email, 
    string? Phone);

// API'den döneceğimiz müşteri bilgileri
public record CustomerResponse(
    Guid Id, 
    string FirstName, 
    string LastName, 
    string Email,
    string? Phone, 
    bool IsActive, 
    DateTime CreatedAt);
