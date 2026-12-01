using Finance.Domain.Enums;
using Finance.Domain.Exceptions;

namespace Finance.Domain.Entities;

//Account sınıfı hesap bilgilerini ve bakiyeyi yönetir. Para yatırma ve çekme işlemlerinde hesap durumunu, tutarın geçerliliğini ve yeterli bakiye olup olmadığını kontrol eder. Bakiye değişikliklerini kontrollü metotlar üzerinden gerçekleştirerek kapsülleme ve iş kurallarının korunmasını sağlar.
public class Account
{
    public Guid Id { get; private set; } = Guid.NewGuid();   // Hesabın benzersiz kimliği
    public Guid CustomerId { get; private set; }             // Hesap sahibi(müşterinin) kimliği
    public string AccountNumber { get; private set; } = default!; // Hesap numarası
    public string Currency { get; private set; } = default!; // Para birimi (TRY, USD...)
    public decimal Balance { get; private set; }             // Bakiye (dışarıdan değiştirilemez)
    public AccountStatus Status { get; private set; } = AccountStatus.Active; // Aktif/Pasif
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;        // Oluşturulma zamanı

    //Account.Balance neden private set?
    //ncapsulation (kapsülleme) sağlamak için. Bakiye değişikliğinin yalnızca Account sınıfındaki Deposit ve Withdraw gibi kontrollü metotlarla yapılmasını istiyoruz. Böylece iş kurallarının dışarıdan ihlal edilmesini önlüyoruz.

    private Account() { } // Sadece EF Core için. Entity Framework Core, veritabanından nesneleri oluştururken parametresiz constructor kullanabilir. Biz bu constructor'ı private yaparak normal kod içerisinden boş bir Account oluşturulmasını engelliyoruz.

    public Account(Guid customerId, string accountNumber, string currency)
    {
        CustomerId = customerId;
        AccountNumber = accountNumber;
        Currency = currency;
    }

    // Para yatırma
    public void Deposit(decimal amount)
    {
        EnsureActive(); //Hesap aktif mi diye kontrol ediyoruz.
        EnsurePositive(amount); //Yatırılacak tutar sıfırdan büyük mü?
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

    public void Activate()
    {
        Status = AccountStatus.Active;
    }
    public void Deactivate()
    {
        Status = AccountStatus.Passive;
    }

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
//EnsureActive() metodunun çalışabilmesi için bir Account nesnesi gerekir. Çünkü nesnenin Status ve Id özelliklerini kullanıyor. bu yüzden sadece void aldı.
//EnsurePositive(decimal amount) ise yalnızca kendisine gönderilen amount değerini kontrol eder. Herhangi bir Account nesnesinin özelliklerine ihtiyaç duymaz. bu yüzden static aldı. 
//Static metotlar nesneye ait durum bilgilerine doğrudan erişmeden çalışabilir. Bir metot yalnızca aldığı parametrelerle işini yapabiliyorsa static tanımlanması uygun olabilir.