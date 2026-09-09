using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;

namespace Credence.Application.UserContext.UseCases.ListRoles;

public sealed class Handler(IRoleRepository roleRepository) : IQueryHandler<Query, Response>
{
    public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
    {
        var roles = await roleRepository.ListAllAsync(cancellationToken);

        var items = roles
            .Select(r => new RoleItem(r.Id, r.Name.Value, [.. r.Permissions.Select(p => p.Code)]))
            .ToList();

        return Result.Success(new Response(items));
    }
}
