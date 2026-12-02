using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        // Check constraint: veritabanı negatif bakiyeyi asla kabul etmez (son savunma hattı)
        builder.ToTable("accounts", t =>
            t.HasCheckConstraint("ck_accounts_balance_non_negative", "\"Balance\" >= 0")); //Hesap bakiyesinin negatif olmasını veritabanı seviyesinde engeller.

        builder.HasKey(a => a.Id);

        builder.Property(a => a.AccountNumber).IsRequired().HasMaxLength(34);
        builder.Property(a => a.Currency).IsRequired().HasMaxLength(3).IsFixedLength();
        builder.Property(a => a.Balance).HasPrecision(19, 4); //Para değerini toplam 19 basamak ve virgülden sonra 4 basamak hassasiyetle saklar.
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(a => a.AccountNumber).IsUnique();
        builder.HasIndex(a => a.CustomerId);

        builder.HasOne<Customer>()
            .WithMany(c => c.Accounts)
            .HasForeignKey(a => a.CustomerId)
            .OnDelete(DeleteBehavior.Restrict); //Hesabı bulunan bir müşterinin doğrudan silinmesini engeller.
    }
}

