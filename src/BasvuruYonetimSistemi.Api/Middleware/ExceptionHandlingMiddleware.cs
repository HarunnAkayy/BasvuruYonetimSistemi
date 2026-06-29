using System.Net;
using System.Text.Json;
using BasvuruYonetimSistemi.Application.Common;
using BasvuruYonetimSistemi.Application.Exceptions;
using FluentValidation;

namespace BasvuruYonetimSistemi.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                "Doğrulama hatası oluştu.",
                validationEx.Errors.Select(e => e.ErrorMessage).ToList()),
            BusinessException businessEx => (
                HttpStatusCode.BadRequest,
                businessEx.Message,
                new List<string> { businessEx.Message }),
            NotFoundException notFoundEx => (
                HttpStatusCode.NotFound,
                notFoundEx.Message,
                new List<string> { notFoundEx.Message }),
            ForbiddenException forbiddenEx => (
                HttpStatusCode.Forbidden,
                forbiddenEx.Message,
                new List<string> { forbiddenEx.Message }),
            UnauthorizedException unauthorizedEx => (
                HttpStatusCode.Unauthorized,
                unauthorizedEx.Message,
                new List<string> { unauthorizedEx.Message }),
            _ => (
                HttpStatusCode.InternalServerError,
                "Beklenmeyen bir hata oluştu.",
                new List<string> { "Sunucu hatası." })
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "İşlenmeyen hata: {Message}", exception.Message);
        else
            _logger.LogWarning(exception, "İş kuralı/istemci hatası: {Message}", exception.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new ApiErrorResponse
        {
            Success = false,
            Message = message,
            Errors = errors
        };

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}
