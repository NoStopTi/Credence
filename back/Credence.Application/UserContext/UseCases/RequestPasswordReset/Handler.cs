using Credence.Application.SharedContext.Security;
using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Credence.Application.UserContext.UseCases.RequestPasswordReset;

public sealed class Handler(
    IUserRepository userRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    IOptions<PasswordResetSettings> passwordResetOptions,
    ILogger<Handler> logger) : ICommandHandler<Command>
{
    private readonly PasswordResetSettings _passwordReset = passwordResetOptions.Value;

    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByEmailAsync(request.Email, cancellationToken);

        // Return success even if user not found — prevents e-mail enumeration
        if (user is null)
            return Result.Success();

        var token = SecureTokenGenerator.Generate();
        var expiresAt = DateTime.UtcNow.AddMinutes(_passwordReset.TokenExpirationMinutes);

        user.RequestPasswordReset(token, expiresAt);
        await unitOfWork.CommitAsync();

        try
        {
            await emailService.SendPasswordResetAsync(user.Email.Address, user.Name.Value, token, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send password reset email to {Email} for user {UserId}", user.Email.Address, user.Id);
        }

        return Result.Success();
    }
}
