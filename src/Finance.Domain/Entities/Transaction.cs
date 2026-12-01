using Finance.Domain.Enums;

namespace Finance.Domain.Entities;

//Bu sınıf, sistemde gerçekleşen finansal hareketleri temsil ediyor.
public class Transaction
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string ReferenceNumber { get; private set; } = default!;  // İşlem numarası
    public TransactionType Type { get; private set; }                // Yatırma/Çekme/Transfer
    public TransactionStatus Status { get; private set; } = TransactionStatus.Pending; // Başta "Beklemede"
    public Guid? SourceAccountId { get; private set; }               // Gönderen hesap (yatırmada boş)
    public Guid? DestinationAccountId { get; private set; }          // Alıcı hesap (çekmede boş)
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = default!;
    public string? FailureReason { get; private set; }               // Başarısızlık nedeni
    public string? IdempotencyKey { get; private set; }              // Aynı isteğin tekrarını engelleyen anahtar
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; private set; }               // Bitiş zamanı

    private Transaction() { } // Sadece EF Core için

    public Transaction(TransactionType type, Guid? sourceId, Guid? destinationId,
        decimal amount, string currency, string? idempotencyKey)
    {
        ReferenceNumber = GenerateReference(); //İşlem için otomatik bir referans numarası üretiyoruz.
        Type = type;
        SourceAccountId = sourceId;
        DestinationAccountId = destinationId;
        Amount = amount;
        Currency = currency;
        IdempotencyKey = idempotencyKey;
    }

    // İşlemi "Tamamlandı" olarak işaretle
    public void MarkCompleted()
    {
        Status = TransactionStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    // İşlemi "Başarısız" olarak işaretle ve nedenini kaydet
    public void MarkFailed(string reason)
    {
        Status = TransactionStatus.Failed;
        FailureReason = reason;
        CompletedAt = DateTime.UtcNow;
    }

    // Örnek çıktı: TRX-20261202-A1B2C3D4E5F6
    private static string GenerateReference() =>
        $"TRX-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}";
}
