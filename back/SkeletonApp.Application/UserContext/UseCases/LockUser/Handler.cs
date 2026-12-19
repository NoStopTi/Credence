using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.LockUser;

public sealed class Handler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        if (request.UserId == request.RequestedByUserId)
            throw new SelfOperationNotAllowedException(UserExceptionsConst.CannotLockOwnAccount);

        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        await GuardLastAdministratorAsync(user.Id, user.HasPermission(PermissionsConst.Identity.Admin), cancellationToken);

        user.Lock(request.Reason);
        await unitOfWork.CommitAsync();

        return Result.Success();
    }

    /// <summary>
    /// Bloquear o último administrador tem o mesmo efeito prático de removê-lo: ninguém mais
    /// consegue entrar no painel para desfazer a operação.
    /// </summary>
    private async Task GuardLastAdministratorAsync(Guid userId, bool isAdministrator, CancellationToken cancellationToken)
    {
        if (!isAdministrator)
            return;

        var remaining = await userRepository.CountActiveUsersWithPermissionAsync(
            PermissionsConst.Identity.Admin, userId, cancellationToken);

        if (remaining == 0)
            throw new LastAdministratorException(UserExceptionsConst.LastAdministratorCannotBeRemoved);
    }
}
