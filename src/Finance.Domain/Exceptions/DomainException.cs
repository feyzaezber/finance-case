namespace Finance.Domain.Exceptions;

public class DomainException(string message) : Exception(message);

public class InsufficientFundsException()
    : DomainException("Yetersiz bakiye.");

public class AccountNotActiveException(Guid accountId)
    : DomainException($"{accountId} numaralı hesap aktif değil.");

//Neden kendi Exception sınıflarımızı oluşturduk?
//İş kurallarına özgü hataları daha anlamlı şekilde yönetmek, hata türlerini birbirinden ayırmak ve uygulamanın hata yönetimini kolaylaştırmak için.

// Kayıt bulunamadı (API'de 404 dönecek)
public class NotFoundException(string message) : DomainException(message);

// Çakışma, örneğin aynı e-posta zaten kayıtlı (API'de 409 dönecek)
public class ConflictException(string message) : DomainException(message);