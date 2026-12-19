using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.Security;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.Settings;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;
using SkeletonApp.Domain.UserContext.ValueObjects;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateUser;

public sealed class Handler(
    IUserRepository userRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    IOptions<EmailConfirmationSettings> emailConfirmationOptions,
    ILogger<Handler> logger) : ICommandHandler<Command, Response>
{
    private readonly EmailConfirmationSettings _emailConfirmation = emailConfirmationOptions.Value;

    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        var newEmail = Email.Create(request.Email);
        var emailChanged = user.Email != newEmail;

        if (emailChanged)
        {
            var emailTaken = await userRepository.ExistsByEmailAsync(newEmail.Address, user.Id, cancellationToken);
            if (emailTaken)
                throw new UserAlreadyExistsException(UserExceptionsConst.UserAlreadyExists);
        }

        user.Rename(request.Name);

        string? confirmationToken = null;

        if (emailChanged)
        {
            user.ChangeEmail(newEmail);
            confirmationToken = SecureTokenGenerator.Generate();
            user.RequestEmailConfirmation(
                confirmationToken,
                DateTime.UtcNow.AddMinutes(_emailConfirmation.TokenExpirationMinutes));
        }

        await unitOfWork.CommitAsync();

        if (confirmationToken is not null)
        {
            try
            {
                await emailService.SendEmailConfirmationAsync(
                    user.Email.Address, user.Name.Value, confirmationToken, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send confirmation email to {Email} for user {UserId}", user.Email.Address, user.Id);
            }
        }

        return Result.Success(new Response(
            user.Id, user.Name.Value, user.Email.Address, emailChanged, user.IsEmailConfirmed));
    }
}
