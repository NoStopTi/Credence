using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Api.Extensions;
using SkeletonApp.Application.SharedContext.Mediator;
using Microsoft.AspNetCore.Mvc;
using AssignCommand = SkeletonApp.Application.UserContext.UseCases.AssignRoleToUser.Command;
using CreateRoleCommand = SkeletonApp.Application.UserContext.UseCases.CreateRole.Command;
using DeleteRoleCommand = SkeletonApp.Application.UserContext.UseCases.DeleteRole.Command;
using GetRoleQuery = SkeletonApp.Application.UserContext.UseCases.GetRole.Query;
using ListRolesQuery = SkeletonApp.Application.UserContext.UseCases.ListRoles.Query;
using RemoveCommand = SkeletonApp.Application.UserContext.UseCases.RemoveRoleFromUser.Command;
using UpdateRoleCommand = SkeletonApp.Application.UserContext.UseCases.UpdateRole.Command;

namespace SkeletonApp.Api.Endpoints;

public static class RoleEndpoints
{
    public static void MapRoleEndpoints(this WebApplication app)
    {
        var roles = app.MapGroup(RoleEndpointConst.Routes.Group)
            .WithTags(RoleEndpointConst.Tags.Roles)
            .RequireAuthorization(PermissionsConst.Identity.Admin);

        roles.MapGet(string.Empty, HandleListRoles);
        roles.MapGet(RoleEndpointConst.Routes.Item, HandleGetRole);
        roles.MapPost(string.Empty, HandleCreateRole);
        roles.MapPut(RoleEndpointConst.Routes.Item, HandleUpdateRole);
        roles.MapDelete(RoleEndpointConst.Routes.Item, HandleDeleteRole);

        var userRoles = app.MapGroup(RoleEndpointConst.Routes.UserRolesGroup)
            .WithTags(RoleEndpointConst.Tags.Roles)
            .RequireAuthorization(PermissionsConst.Identity.Admin);

        userRoles.MapPost(RoleEndpointConst.Routes.UserRoleItem, HandleAssignRole);
        userRoles.MapDelete(RoleEndpointConst.Routes.UserRoleItem, HandleRemoveRole);
    }

    private static async Task<IResult> HandleListRoles(ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new ListRolesQuery(), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleGetRole(Guid id, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new GetRoleQuery(id), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleCreateRole(
        [FromBody] CreateRoleCommand command, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Results.Created($"{RoleEndpointConst.Routes.RoleLocation}{result.Value.RoleId}", result.Value);
    }

    private static async Task<IResult> HandleUpdateRole(
        Guid id, [FromBody] UpdateRoleRequest request, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new UpdateRoleCommand(id, request.Name, request.PermissionCodes), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleDeleteRole(Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new DeleteRoleCommand(id), ct);
        return Results.Ok(new { message = RoleEndpointConst.Messages.RoleDeleted });
    }

    private static async Task<IResult> HandleAssignRole(
        Guid userId, Guid roleId, ISender sender, CancellationToken ct)
    {
        await sender.Send(new AssignCommand(userId, roleId), ct);
        return Results.Ok(new { message = RoleEndpointConst.Messages.RoleAssigned });
    }

    private static async Task<IResult> HandleRemoveRole(
        Guid userId, Guid roleId, HttpContext ctx, ISender sender, CancellationToken ct)
    {
        await sender.Send(new RemoveCommand(userId, roleId, ctx.RequireUserId()), ct);
        return Results.Ok(new { message = RoleEndpointConst.Messages.RoleRemoved });
    }

    private sealed record UpdateRoleRequest(string Name, IReadOnlyList<string> PermissionCodes);
}
