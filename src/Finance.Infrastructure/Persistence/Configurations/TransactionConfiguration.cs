using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions", t =>
            t.HasCheckConstraint("ck_transactions_amount_positive", "\"Amount\" > 0")); //İşlem tutarının sıfırdan büyük olmasını zorunlu kılar.

        builder.HasKey(t => t.Id);

        builder.Property(t => t.ReferenceNumber).IsRequired().HasMaxLength(40);
        builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(20); //HasConversion<string>(): Enum değerlerini veritabanında sayısal değer yerine metin olarak saklar. Örneğin Completed.
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Amount).HasPrecision(19, 4);
        builder.Property(t => t.Currency).IsRequired().HasMaxLength(3).IsFixedLength();
        builder.Property(t => t.FailureReason).HasMaxLength(500);
        builder.Property(t => t.IdempotencyKey).HasMaxLength(100);

        builder.HasIndex(t => t.ReferenceNumber).IsUnique();
        builder.HasIndex(t => t.IdempotencyKey).IsUnique(); //Aynı anahtarla birden fazla işlem kaydedilmesini engeller.

        // İşlem geçmişi sorgularını hızlandıran bileşik indeksler
        builder.HasIndex(t => new { t.SourceAccountId, t.CreatedAt });
        builder.HasIndex(t => new { t.DestinationAccountId, t.CreatedAt });

        builder.HasOne<Account>().WithMany()
            .HasForeignKey(t => t.SourceAccountId).OnDelete(DeleteBehavior.Restrict); //DeleteBehavior.Restrict: Geçmiş işlemlerin bağlı olduğu hesapların silinmesini engeller.
        builder.HasOne<Account>().WithMany()
            .HasForeignKey(t => t.DestinationAccountId).OnDelete(DeleteBehavior.Restrict);
    }
}

