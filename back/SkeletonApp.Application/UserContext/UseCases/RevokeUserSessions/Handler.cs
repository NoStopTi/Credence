using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.RevokeUserSessions;

public sealed class Handler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        user.RevokeRefreshToken();
        user.ClearTwoFactorTemporaryToken();
        await unitOfWork.CommitAsync();

        return Result.Success();
    }
}
