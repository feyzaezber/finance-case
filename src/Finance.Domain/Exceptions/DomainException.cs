namespace Finance.Domain.Exceptions;

public class DomainException(string message) : Exception(message);

public class InsufficientFundsException()
    : DomainException("Yetersiz bakiye.");

public class AccountNotActiveException(Guid accountId)
    : DomainException($"{accountId} numaralı hesap aktif değil.");