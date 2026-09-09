using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.DisableUserTwoFactor;

public sealed class Handler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        if (!user.TwoFactorEnabled)
            throw new TwoFactorNotEnabledException(UserExceptionsConst.TwoFactorNotEnabledForUser);

        user.DisableTwoFactor();
        await unitOfWork.CommitAsync();

        return Result.Success();
    }
}
