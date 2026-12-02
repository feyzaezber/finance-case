using Finance.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Middleware;

//Ne yapıyor? Her isteği bir try/catch ile sarar. Servis katmanından bir hata fırlayınca burada yakalanır ve doğru HTTP koduna çevrilir. 
public class ExceptionHandlingMiddleware(
    RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);   // isteği zincirdeki sonraki adıma ilet
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        // Sıra önemli: NotFound ve Conflict, DomainException'dan türediği için önce yazılır
        var (status, title) = ex switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "Doğrulama hatası"),
            NotFoundException => (StatusCodes.Status404NotFound, "Kayıt bulunamadı"),
            ConflictException => (StatusCodes.Status409Conflict, "Çakışma"),
            DomainException => (StatusCodes.Status422UnprocessableEntity, "İş kuralı ihlali"),
            _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen hata")
        };

        // Beklenmeyen hatayı logla, istemciye iç detay sızdırma
        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(ex, "Beklenmeyen hata oluştu.");

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = status == StatusCodes.Status500InternalServerError
                ? "Beklenmeyen bir hata oluştu."
                : ex.Message
        };

        if (ex is ValidationException validation)
            problem.Extensions["errors"] = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        context.Response.Clear();
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(problem);
    }
}