using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.GetRole;

public sealed class Handler(IRoleRepository roleRepository) : IQueryHandler<Query, Response>
{
    public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
    {
        var role = await roleRepository.FindByIdAsync(request.RoleId, cancellationToken)
            ?? throw new RoleNotFoundException(UserExceptionsConst.RoleNotFound);

        var assignedUserCount = await roleRepository.CountUsersAsync(role.Id, cancellationToken);

        return Result.Success(new Response(
            role.Id,
            role.Name.Value,
            role.Name.Value == RoleConst.AdministratorName,
            assignedUserCount,
            [.. role.Permissions.Select(p => new RolePermissionDetail(p.Code, p.Description))]));
    }
}
