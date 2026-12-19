using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Entities;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.CreateRole;

public sealed class Handler(
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Command, Response>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var nameAlreadyExists = await roleRepository.ExistsByNameAsync(request.Name, cancellationToken);
        if (nameAlreadyExists)
            throw new RoleAlreadyExistsException(UserExceptionsConst.RoleAlreadyExists);

        var permissions = await permissionRepository.FindByCodesAsync(request.PermissionCodes, cancellationToken);
        if (permissions.Count != request.PermissionCodes.Distinct().Count())
            throw new PermissionNotFoundException(UserExceptionsConst.PermissionNotFound);

        var role = Role.Create(request.Name);
        foreach (var permission in permissions)
            role.GrantPermission(permission);

        await roleRepository.AddAsync(role, cancellationToken);
        await unitOfWork.CommitAsync();

        return Result.Success(new Response(role.Id, role.Name.Value, [.. role.Permissions.Select(p => p.Code)]));
    }
}
