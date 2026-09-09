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
            EmailNotConfirmedException => (StatusCodes.Status403Forbidden, exception.Message),
            EmailConfirmationTokenInvalidException => (StatusCodes.Status400BadRequest, exception.Message),
            EmailConfirmationTokenExpiredException => (StatusCodes.Status400BadRequest, exception.Message),
            InvalidEmailException => (StatusCodes.Status400BadRequest, exception.Message),
            RoleNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            RoleAlreadyExistsException => (StatusCodes.Status409Conflict, exception.Message),
            PermissionNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            ClientNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            ClientAlreadyExistsException => (StatusCodes.Status409Conflict, exception.Message),
            ClientInactiveException => (StatusCodes.Status403Forbidden, exception.Message),
            InvalidClientCredentialsException => (StatusCodes.Status401Unauthorized, exception.Message),
            PermissionNotAllowedForProvisioningException => (StatusCodes.Status403Forbidden, exception.Message),
            InvalidUserNameException => (StatusCodes.Status400BadRequest, exception.Message),
            InvalidRoleNameException => (StatusCodes.Status400BadRequest, exception.Message),
            InvalidClientNameException => (StatusCodes.Status400BadRequest, exception.Message),
            InvalidCurrentPasswordException => (StatusCodes.Status400BadRequest, exception.Message),
            EmailAlreadyConfirmedException => (StatusCodes.Status409Conflict, exception.Message),
            TwoFactorNotEnabledException => (StatusCodes.Status409Conflict, exception.Message),
            RoleInUseException => (StatusCodes.Status409Conflict, exception.Message),
            ProtectedRoleException => (StatusCodes.Status403Forbidden, exception.Message),
            SelfOperationNotAllowedException => (StatusCodes.Status403Forbidden, exception.Message),
            LastAdministratorException => (StatusCodes.Status409Conflict, exception.Message),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, exception.Message),
            DomainException => (StatusCodes.Status400BadRequest, exception.Message),

            _ => (StatusCodes.Status500InternalServerError, ExceptionMiddlewareConst.InternalServerError)
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new { statusCode, message };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
