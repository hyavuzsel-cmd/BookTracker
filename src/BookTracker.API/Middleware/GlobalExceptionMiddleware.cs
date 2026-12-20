using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace BookTracker.API.Middleware;

public class GlobalExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İşlenmeyen bir hata oluştu: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            KeyNotFoundException => (HttpStatusCode.NotFound, "Kaynak bulunamadı", exception.Message),
            ArgumentException => (HttpStatusCode.BadRequest, "Geçersiz istek", exception.Message),
            InvalidOperationException => (HttpStatusCode.ServiceUnavailable, "AI servisi yapılandırılmadı", exception.Message),
            HttpRequestException => (HttpStatusCode.BadGateway, "Dış servis hatası", "AI servisine ulaşılamadı veya geçersiz yanıt alındı."),
            _ => (HttpStatusCode.InternalServerError, "Sunucu hatası", "Beklenmeyen bir hata oluştu.")
        };

        var problem = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = detail
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(problem, JsonOptions),
            context.RequestAborted);
    }
}
