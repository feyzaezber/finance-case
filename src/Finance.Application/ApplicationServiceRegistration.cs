using Finance.Application.Accounts;
using Finance.Application.Customers;
using Finance.Application.Reports;
using Finance.Application.Transactions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services) //AddApplication: Tüm Application bağımlılıklarını tek bir metotla kaydetmemizi sağlar.
    {
        services.AddScoped<ICustomerService, CustomerService>(); //AddScoped: Her HTTP isteği kapsamında ilgili servis için bir örnek oluşturulmasını sağlar.
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<ITransactionQueryService, TransactionQueryService>();
        services.AddScoped<IReportService, ReportService>();

        services.AddValidatorsFromAssemblyContaining<SaveCustomerRequestValidator>(); //AddValidatorsFromAssemblyContaining: Application katmanındaki FluentValidation doğrulayıcılarını otomatik bulup kaydeder.
        return services;
    }
}
