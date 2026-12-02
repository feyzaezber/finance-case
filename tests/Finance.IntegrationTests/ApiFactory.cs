using Finance.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Xunit;

namespace Finance.IntegrationTests;

// Her test sınıfı için geçici bir Postgres container'ı kaldırır ve API'yi ona bağlar
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:17").Build();

    public async Task InitializeAsync()
    {
        await _db.StartAsync();   // container ayağa kalkar

        // Services'e ilk erişim API'yi başlatır; şema migration ile kurulur
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FinanceDbContext>();
        await context.Database.MigrateAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Geliştirme veritabanı yerine test container'ının bağlantısını kullan
        var connectionString = _db.GetConnectionString();
        builder.UseSetting("ConnectionStrings:DefaultConnection", connectionString);
        builder.UseSetting("ConnectionStrings:Default", connectionString);
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _db.DisposeAsync();
        await base.DisposeAsync();
    }
}

//Test başladığında geçici PostgreSQL veritabanı oluşturuyor.
//API'yi bu test veritabanına bağlıyor.
//Migration dosyalarını çalıştırarak tabloları oluşturuyor.
//Testler bitince geçici veritabanını kapatıyor.
