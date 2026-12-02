using Finance.Domain.Enums;

namespace Finance.Application.Accounts;

// Hesap açma isteği: hangi müşteri, hangi para birimi
public record CreateAccountRequest(Guid CustomerId, string Currency); //Yeni hesap açılırken API'ye gönderilecek bilgiler. Müşteri ID'si ve para birimi yeterli.

public record AccountResponse(
    Guid Id, Guid CustomerId, string AccountNumber, string Currency,
    decimal Balance, AccountStatus Status, DateTime CreatedAt); //Hesap oluşturulduğunda veya sorgulandığında API'nin döndüreceği bilgiler.

//record kullanmamızın nedeni DTO'ların esas olarak veri taşımak için kullanılmasıdır.