using SkeletonApp.Application.SharedContext.Security;
using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SkeletonApp.Application.UserContext.UseCases.RequestPasswordReset;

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
