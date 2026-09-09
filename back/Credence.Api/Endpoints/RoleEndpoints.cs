using Credence.Api.Authorization;
using Credence.Api.Extensions;
using Credence.Application.SharedContext.Mediator;
using Microsoft.AspNetCore.Mvc;
using AssignCommand = Credence.Application.UserContext.UseCases.AssignRoleToUser.Command;
using CreateRoleCommand = Credence.Application.UserContext.UseCases.CreateRole.Command;
using DeleteRoleCommand = Credence.Application.UserContext.UseCases.DeleteRole.Command;
using GetRoleQuery = Credence.Application.UserContext.UseCases.GetRole.Query;
using ListRolesQuery = Credence.Application.UserContext.UseCases.ListRoles.Query;
using RemoveCommand = Credence.Application.UserContext.UseCases.RemoveRoleFromUser.Command;
using UpdateRoleCommand = Credence.Application.UserContext.UseCases.UpdateRole.Command;

namespace Credence.Api.Endpoints;

public static class RoleEndpoints
{
    public static void MapRoleEndpoints(this WebApplication app)
    {
        var roles = app.MapGroup(RoleEndpointConst.Routes.Group)
            .WithTags(RoleEndpointConst.Tags.Roles)
            .RequireAuthorization(AuthorizationPolicyConst.IdentityAdmin);

        roles.MapGet(string.Empty, HandleListRoles);
        roles.MapGet(RoleEndpointConst.Routes.Item, HandleGetRole);
        roles.MapPost(string.Empty, HandleCreateRole);
        roles.MapPut(RoleEndpointConst.Routes.Item, HandleUpdateRole);
        roles.MapDelete(RoleEndpointConst.Routes.Item, HandleDeleteRole);

        var userRoles = app.MapGroup(RoleEndpointConst.Routes.UserRolesGroup)
            .WithTags(RoleEndpointConst.Tags.Roles)
            .RequireAuthorization(AuthorizationPolicyConst.IdentityAdmin);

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
