using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Application.SharedContext.Mediator;
using ListPermissionsQuery = SkeletonApp.Application.UserContext.UseCases.ListPermissions.Query;

namespace SkeletonApp.Api.Endpoints;

public static class PermissionEndpoints
{
    public static void MapPermissionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup(PermissionEndpointConst.Routes.Group)
            .WithTags(PermissionEndpointConst.Tags.Permissions)
            .RequireAuthorization(PermissionsConst.Identity.Admin);

        group.MapGet(string.Empty, HandleList);
    }

    private static async Task<IResult> HandleList(ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new ListPermissionsQuery(), ct);
        return Results.Ok(result.Value);
    }
}
