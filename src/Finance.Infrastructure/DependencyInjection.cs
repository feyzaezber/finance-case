using Finance.Application.Accounts;
using Finance.Application.Customers;
using Finance.Application.Transactions;
using Finance.Infrastructure.Persistence;
using Finance.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Finance.Application.Reports;

namespace Finance.Infrastructure;

public static class DependencyInjection
{
    // AddInfrastructure: Altyapı katmanındaki servisleri tek noktadan kaydetmemizi sağlıyor.
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, string connectionString)
    {
        // Veritabanı bağlantısı: UseNpgsql bilgisi sadece Infrastructure'da kalır
        services.AddDbContext<FinanceDbContext>(options => options.UseNpgsql(connectionString));

        // Repository kayıtları: arayüz -> gerçek sınıf
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IReportRepository, ReportRepository>();

        return services;
    }
}
