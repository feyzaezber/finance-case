using Finance.Application.Customers;
using Finance.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure( //AddInfrastructure: Altyapı katmanındaki servisleri tek noktadan kaydetmemizi sağlıyor.
        this IServiceCollection services)
    {
        services.AddScoped<ICustomerRepository, CustomerRepository>();

        return services;
    }
}
