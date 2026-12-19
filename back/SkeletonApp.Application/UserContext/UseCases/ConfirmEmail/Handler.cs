using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Logging;

namespace SkeletonApp.Application.UserContext.UseCases.ConfirmEmail;

public sealed class Handler(
    IUserRepository userRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    ILogger<Handler> logger) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByEmailConfirmationTokenAsync(request.Token, cancellationToken)
            ?? throw new EmailConfirmationTokenInvalidException(UserExceptionsConst.EmailConfirmationTokenInvalid);

        user.ConfirmEmail(request.Token);
        await unitOfWork.CommitAsync();

        try
        {
            await emailService.SendWelcomeAsync(user.Email.Address, user.Name.Value, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send welcome email to {Email} for user {UserId}", user.Email.Address, user.Id);
        }

        return Result.Success();
    }
}
