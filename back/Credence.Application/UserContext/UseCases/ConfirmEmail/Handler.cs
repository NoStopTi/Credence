using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.ConfirmEmail;

public sealed class Handler(
    IUserRepository userRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByEmailConfirmationTokenAsync(request.Token, cancellationToken)
            ?? throw new EmailConfirmationTokenInvalidException(UserExceptionsConst.EmailConfirmationTokenInvalid);

        user.ConfirmEmail(request.Token);
        await unitOfWork.CommitAsync();

        await emailService.SendWelcomeAsync(user.Email.Address, user.Name, cancellationToken);

        return Result.Success();
    }
}
