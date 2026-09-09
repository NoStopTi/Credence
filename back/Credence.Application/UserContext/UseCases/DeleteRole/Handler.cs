using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.DeleteRole;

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
