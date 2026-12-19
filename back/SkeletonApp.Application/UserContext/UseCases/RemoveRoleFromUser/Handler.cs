using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.RemoveRoleFromUser;

public sealed class Handler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        var role = await roleRepository.FindByIdAsync(request.RoleId, cancellationToken)
            ?? throw new RoleNotFoundException(UserExceptionsConst.RoleNotFound);

        GuardSelfDemotion(request, user, role);
        await GuardLastAdministratorAsync(user, role, cancellationToken);

        user.RemoveRole(role);
        await unitOfWork.CommitAsync();

        return Result.Success();
    }

    private static void GuardSelfDemotion(Command request, User user, Role role)
    {
        if (request.UserId != request.RequestedByUserId)
            return;

        if (!LosesAdministration(user, role))
            return;

        throw new SelfOperationNotAllowedException(UserExceptionsConst.CannotRemoveOwnAdminRole);
    }

    private async Task GuardLastAdministratorAsync(User user, Role role, CancellationToken cancellationToken)
    {
        if (!LosesAdministration(user, role))
            return;

        var remaining = await userRepository.CountActiveUsersWithPermissionAsync(
            PermissionsConst.Identity.Admin, user.Id, cancellationToken);

        if (remaining == 0)
            throw new LastAdministratorException(UserExceptionsConst.LastAdministratorCannotBeRemoved);
    }

    /// <summary>
    /// Verdadeiro quando este é o único papel do usuário que ainda carrega identity.admin —
    /// ou seja, quando removê-lo tira dele a administração do sistema.
    /// </summary>
    private static bool LosesAdministration(User user, Role role)
    {
        if (!user.HasPermission(PermissionsConst.Identity.Admin))
            return false;

        return !user.Roles
            .Where(r => r.Id != role.Id)
            .Any(r => r.Permissions.Any(p => p.Code == PermissionsConst.Identity.Admin));
    }
}
