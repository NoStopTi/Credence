using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;

namespace Credence.Application.UserContext.UseCases.ListPermissions;

public sealed class Handler(IPermissionRepository permissionRepository) : IQueryHandler<Query, Response>
{
    public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
    {
        var permissions = await permissionRepository.ListAllAsync(cancellationToken);

        var items = permissions
            .Select(p => new PermissionItem(p.Code, p.Description))
            .ToList();

        return Result.Success(new Response(items));
    }
}
