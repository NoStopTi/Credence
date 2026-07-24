using Credence.Domain.SharedContext.Exceptions;
using Credence.Domain.UserContext.Exceptions;
using FluentValidation;
using System.Text.Json;

namespace Credence.Api.Middlewares;

public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var (statusCode, message) = exception switch
        {
            ValidationException validationEx => (StatusCodes.Status422UnprocessableEntity,
                string.Join(" | ", validationEx.Errors.Select(e => e.ErrorMessage))),

            UserAlreadyExistsException => (StatusCodes.Status409Conflict, exception.Message),
            UserNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            InvalidCredentialsException => (StatusCodes.Status401Unauthorized, exception.Message),
            UserLockedException => (StatusCodes.Status403Forbidden, exception.Message),
            PasswordExpiredException => (StatusCodes.Status403Forbidden, exception.Message),
            InvalidPasswordResetTokenException => (StatusCodes.Status400BadRequest, exception.Message),
            PasswordResetTokenExpiredException => (StatusCodes.Status400BadRequest, exception.Message),
            InvalidRefreshTokenException => (StatusCodes.Status401Unauthorized, exception.Message),
            InvalidTwoFactorCodeException => (StatusCodes.Status400BadRequest, exception.Message),
            InvalidTwoFactorSessionException => (StatusCodes.Status401Unauthorized, exception.Message),
            DomainException => (StatusCodes.Status400BadRequest, exception.Message),

            _ => (StatusCodes.Status500InternalServerError, ExceptionMiddlewareConst.InternalServerError)
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new { statusCode, message };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
