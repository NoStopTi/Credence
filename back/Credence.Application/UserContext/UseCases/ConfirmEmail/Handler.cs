using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Logging;

namespace Credence.Application.UserContext.UseCases.ConfirmEmail;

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
