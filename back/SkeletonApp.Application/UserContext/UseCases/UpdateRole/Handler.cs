using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateRole;

public sealed class Handler(
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command, Response>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var role = await roleRepository.FindByIdAsync(request.RoleId, cancellationToken)
            ?? throw new RoleNotFoundException(UserExceptionsConst.RoleNotFound);

        // O papel semeado com todas as permissões é a rede de segurança do sistema: se ele
        // pudesse ser renomeado ou esvaziado, um erro de edição deixaria o SkeletonApp sem
        // administrador — o mesmo estado sem saída que a trava de último administrador evita.
        if (role.Name.Value == RoleConst.AdministratorName)
            throw new ProtectedRoleException(UserExceptionsConst.AdministratorRoleIsProtected);

        var nameTaken = await roleRepository.ExistsByNameAsync(request.Name, role.Id, cancellationToken);
        if (nameTaken)
            throw new RoleAlreadyExistsException(UserExceptionsConst.RoleAlreadyExists);

        var permissions = await permissionRepository.FindByCodesAsync(request.PermissionCodes, cancellationToken);
        if (permissions.Count != request.PermissionCodes.Distinct().Count())
            throw new PermissionNotFoundException(UserExceptionsConst.PermissionNotFound);

        role.Rename(request.Name);
        role.SetPermissions(permissions);

        await unitOfWork.CommitAsync();

        return Result.Success(new Response(
            role.Id, role.Name.Value, [.. role.Permissions.Select(p => p.Code)]));
    }
}
