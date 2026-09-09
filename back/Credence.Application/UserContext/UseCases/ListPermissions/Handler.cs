using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Domain.UserContext.Constants;

namespace Credence.Application.UserContext.UseCases.ListPermissions;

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
