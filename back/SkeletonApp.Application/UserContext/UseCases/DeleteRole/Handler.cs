using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.DeleteRole;

public sealed class Handler(
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var role = await roleRepository.FindByIdAsync(request.RoleId, cancellationToken)
            ?? throw new RoleNotFoundException(UserExceptionsConst.RoleNotFound);

        if (role.Name.Value == RoleConst.AdministratorName)
            throw new ProtectedRoleException(UserExceptionsConst.AdministratorRoleIsProtected);

        // Remover um papel ainda atribuído tiraria permissões de vários usuários de uma vez,
        // sem que quem apagou visse quem seria afetado. Exigir a desatribuição antes torna
        // essa consequência explícita.
        var assignedUserCount = await roleRepository.CountUsersAsync(role.Id, cancellationToken);
        if (assignedUserCount > 0)
            throw new RoleInUseException(UserExceptionsConst.RoleInUse);

        roleRepository.Remove(role);
        await unitOfWork.CommitAsync();

        return Result.Success();
    }
}
