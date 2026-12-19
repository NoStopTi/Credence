using SkeletonApp.Application.SharedContext.Security;
using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.Settings;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Domain.UserContext.Exceptions;
using SkeletonApp.Domain.UserContext.ValueObjects;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SkeletonApp.Application.UserContext.UseCases.Register;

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

        var confirmationToken = SecureTokenGenerator.Generate();
        var confirmationExpiresAt = DateTime.UtcNow.AddMinutes(_emailConfirmation.TokenExpirationMinutes);
        user.RequestEmailConfirmation(confirmationToken, confirmationExpiresAt);

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.CommitAsync();

        try
        {
            await emailService.SendEmailConfirmationAsync(user.Email.Address, user.Name.Value, confirmationToken, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send confirmation email to {Email} for user {UserId}", user.Email.Address, user.Id);
        }

        return Result.Success(new Response(user.Id, user.Email.Address, user.Name.Value));
    }
}
