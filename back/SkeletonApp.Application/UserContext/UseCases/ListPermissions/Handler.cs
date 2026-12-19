using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Application.UserContext.UseCases.ListPermissions;

public sealed class Handler(IPermissionRepository permissionRepository) : IQueryHandler<Query, Response>
{
    public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
    {
        var permissions = await permissionRepository.ListAllAsync(cancellationToken);

        var items = permissions
            .Select(p => new PermissionItem(p.Code, p.Description, GroupOf(p.Code)))
            .ToList();

        return Result.Success(new Response(items));
    }

    private static string GroupOf(string code)
    {
        var separatorIndex = code.IndexOf(PermissionsConst.CodeGroupSeparator);
        return separatorIndex < 0 ? code : code[..separatorIndex];
    }
}
