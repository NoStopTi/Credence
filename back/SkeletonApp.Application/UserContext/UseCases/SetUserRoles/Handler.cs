using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.SetUserRoles;

public sealed class Handler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command, Response>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        var requestedIds = request.RoleIds.Distinct().ToList();
        var roles = await roleRepository.FindByIdsAsync(requestedIds, cancellationToken);

        if (roles.Count != requestedIds.Count)
            throw new RoleNotFoundException(UserExceptionsConst.RoleNotFound);

        GuardSelfDemotion(request, user, roles);
        await GuardLastAdministratorAsync(user, roles, cancellationToken);

        user.SetRoles(roles);
        await unitOfWork.CommitAsync();

        return Result.Success(new Response(
            user.Id,
            [.. user.Roles.Select(r => new RoleAssignment(r.Id, r.Name.Value))],
            user.EffectivePermissionCodes()));
    }

    /// <summary>
    /// Impede o administrador de tirar a própria permissão de administração e se trancar
    /// para fora do painel na mesma requisição.
    /// </summary>
    private static void GuardSelfDemotion(Command request, User user, IReadOnlyList<Role> newRoles)
    {
        if (request.UserId != request.RequestedByUserId)
            return;

        if (!user.HasPermission(PermissionsConst.Identity.Admin))
            return;

        var keepsAdmin = newRoles.Any(role =>
            role.Permissions.Any(permission => permission.Code == PermissionsConst.Identity.Admin));

        if (!keepsAdmin)
            throw new SelfOperationNotAllowedException(UserExceptionsConst.CannotRemoveOwnAdminRole);
    }

    private async Task GuardLastAdministratorAsync(User user, IReadOnlyList<Role> newRoles, CancellationToken cancellationToken)
    {
        var wasAdministrator = user.HasPermission(PermissionsConst.Identity.Admin);
        var staysAdministrator = newRoles.Any(role =>
            role.Permissions.Any(permission => permission.Code == PermissionsConst.Identity.Admin));

        if (!wasAdministrator || staysAdministrator)
            return;

        var remaining = await userRepository.CountActiveUsersWithPermissionAsync(
            PermissionsConst.Identity.Admin, user.Id, cancellationToken);

        if (remaining == 0)
            throw new LastAdministratorException(UserExceptionsConst.LastAdministratorCannotBeRemoved);
    }
}
