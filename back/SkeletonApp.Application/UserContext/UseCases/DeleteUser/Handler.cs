using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.DeleteUser;

public sealed class Handler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        if (request.UserId == request.RequestedByUserId)
            throw new SelfOperationNotAllowedException(UserExceptionsConst.CannotDeleteOwnAccount);

        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        await GuardLastAdministratorAsync(user.Id, user.HasPermission(PermissionsConst.Identity.Admin), cancellationToken);

        userRepository.Remove(user);
        await unitOfWork.CommitAsync();

        return Result.Success();
    }

    /// <summary>
    /// Sem esta trava seria possível remover o último administrador e deixar o sistema sem
    /// ninguém capaz de administrar usuários, papéis ou clients — um estado do qual só se sai
    /// mexendo direto no banco.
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
