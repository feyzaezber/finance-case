namespace Finance.Domain.Exceptions;

public class DomainException(string message) : Exception(message);

public class InsufficientFundsException()
    : DomainException("Yetersiz bakiye.");

public class AccountNotActiveException(Guid accountId)
    : DomainException($"{accountId} numaralı hesap aktif değil.");

//Neden kendi Exception sınıflarımızı oluşturduk?
//İş kurallarına özgü hataları daha anlamlı şekilde yönetmek, hata türlerini birbirinden ayırmak ve uygulamanın hata yönetimini kolaylaştırmak için.