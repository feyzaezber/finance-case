using Finance.Domain.Enums;
using Finance.Domain.Exceptions;

namespace Finance.Domain.Entities;

public class Account
{
    public Guid Id { get; private set; } = Guid.NewGuid();   // Hesabın benzersiz kimliği
    public Guid CustomerId { get; private set; }             // Hesap sahibi müşteri
    public string AccountNumber { get; private set; } = default!; // Hesap numarası
    public string Currency { get; private set; } = default!; // Para birimi (TRY, USD...)
    public decimal Balance { get; private set; }             // Bakiye (dışarıdan değiştirilemez)
    public AccountStatus Status { get; private set; } = AccountStatus.Active; // Aktif/Pasif
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;        // Oluşturulma zamanı

    private Account() { } // Sadece EF Core için

    public Account(Guid customerId, string accountNumber, string currency)
    {
        CustomerId = customerId;
        AccountNumber = accountNumber;
        Currency = currency;
    }

    // Para yatırma
    public void Deposit(decimal amount)
    {
        EnsureActive();
        EnsurePositive(amount);
        Balance += amount;
    }

    // Para çekme
    public void Withdraw(decimal amount)
    {
        EnsureActive();
        EnsurePositive(amount);
        if (Balance < amount) throw new InsufficientFundsException();
        Balance -= amount;
    }

    public void Activate() => Status = AccountStatus.Active;
    public void Deactivate() => Status = AccountStatus.Passive;

    // Hesap pasifse hata fırlat
    private void EnsureActive()
    {
        if (Status != AccountStatus.Active) throw new AccountNotActiveException(Id);
    }

    // Tutar sıfır veya negatifse hata fırlat
    private static void EnsurePositive(decimal amount)
    {
        if (amount <= 0) throw new DomainException("Tutar sıfırdan büyük olmalıdır.");
    }
}