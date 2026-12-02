
using System.Security.Cryptography;
using System.Text;

namespace Finance.Api.Middleware;

public class ApiKeyMiddleware(
    RequestDelegate next,
    IConfiguration configuration)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // Swagger arayüzüne ve dokümantasyonuna erişim serbest.
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            await next(context);
            return;
        }

        var configuredApiKey = configuration["ApiKey"];

        if (string.IsNullOrWhiteSpace(configuredApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "API Key yapılandırılmamış."
            });
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-API-Key", out var providedApiKey) ||
            !IsValidApiKey(configuredApiKey, providedApiKey.ToString()))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "Geçersiz veya eksik API Key."
            });
            return;
        }

        await next(context);
    }

    private static bool IsValidApiKey(string expected, string provided)
    {
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var providedBytes = Encoding.UTF8.GetBytes(provided);

        return CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
    }
}

