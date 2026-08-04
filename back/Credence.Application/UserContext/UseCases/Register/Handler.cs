using System.Security.Cryptography;
using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.Settings;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Entities;
using Credence.Domain.UserContext.Exceptions;
using Credence.Domain.UserContext.ValueObjects;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Credence.Application.UserContext.UseCases.Register;

public sealed class Handler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    IOptions<LoginPolicySettings> loginPolicyOptions,
    IOptions<EmailConfirmationSettings> emailConfirmationOptions,
    ILogger<Handler> logger) : ICommandHandler<Command, Response>
{
    private readonly LoginPolicySettings _loginPolicy = loginPolicyOptions.Value;
    private readonly EmailConfirmationSettings _emailConfirmation = emailConfirmationOptions.Value;

    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var emailAlreadyExists = await userRepository.ExistsByEmailAsync(request.Email, cancellationToken);
        if (emailAlreadyExists)
            throw new UserAlreadyExistsException(UserExceptionsConst.UserAlreadyExists);

        var email = Email.Create(request.Email);
        var passwordHash = passwordHasher.Hash(request.Password);
        var passwordExpiresAt = DateTime.UtcNow.AddDays(_loginPolicy.PasswordExpirationDays);

        var user = User.Create(request.Name, email, passwordHash, passwordExpiresAt);

        var confirmationToken = GenerateSecureToken();
        var confirmationExpiresAt = DateTime.UtcNow.AddMinutes(_emailConfirmation.TokenExpirationMinutes);
        user.RequestEmailConfirmation(confirmationToken, confirmationExpiresAt);

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.CommitAsync();

        try
        {
            await emailService.SendEmailConfirmationAsync(user.Email.Address, user.Name, confirmationToken, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send confirmation email to {Email} for user {UserId}", user.Email.Address, user.Id);
        }

        return Result.Success(new Response(user.Id, user.Email.Address, user.Name));
    }

    private static string GenerateSecureToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "_").TrimEnd('=');
    }
}
