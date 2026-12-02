using FluentValidation;
using Finance.Application.Customers;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services) //AddApplication: Tüm Application bağımlılıklarını tek bir metotla kaydetmemizi sağlar.
    {
        services.AddScoped<ICustomerService, CustomerService>(); //AddScoped: Her HTTP isteği kapsamında ilgili servis için bir örnek oluşturulmasını sağlar.
        services.AddValidatorsFromAssemblyContaining<SaveCustomerRequestValidator>(); //AddValidatorsFromAssemblyContaining: Application katmanındaki FluentValidation doğrulayıcılarını otomatik bulup kaydeder.
        return services;
    }
}
