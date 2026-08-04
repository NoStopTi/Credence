using Credence.Api.Authorization;
using Credence.Application.SharedContext.Mediator;
using Microsoft.AspNetCore.Mvc;
using AssignCommand = Credence.Application.UserContext.UseCases.AssignRoleToUser.Command;
using CreateRoleCommand = Credence.Application.UserContext.UseCases.CreateRole.Command;
using ListRolesQuery = Credence.Application.UserContext.UseCases.ListRoles.Query;
using RemoveCommand = Credence.Application.UserContext.UseCases.RemoveRoleFromUser.Command;

namespace Credence.Api.Endpoints;

public static class RoleEndpoints
{
    public static void MapRoleEndpoints(this WebApplication app)
    {
        var roles = app.MapGroup(RoleEndpointConst.Routes.Group)
            .WithTags(RoleEndpointConst.Tags.Roles)
            .RequireAuthorization(AuthorizationPolicyConst.IdentityAdmin);

        roles.MapGet(string.Empty, HandleListRoles);
        roles.MapPost(string.Empty, HandleCreateRole);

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

    private static async Task<IResult> HandleCreateRole(
        [FromBody] CreateRoleCommand command, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Results.Created($"{RoleEndpointConst.Routes.RoleLocation}{result.Value.RoleId}", result.Value);
    }

    private static async Task<IResult> HandleAssignRole(
        Guid userId, Guid roleId, ISender sender, CancellationToken ct)
    {
        await sender.Send(new AssignCommand(userId, roleId), ct);
        return Results.Ok(new { message = RoleEndpointConst.Messages.RoleAssigned });
    }

    private static async Task<IResult> HandleRemoveRole(
        Guid userId, Guid roleId, ISender sender, CancellationToken ct)
    {
        await sender.Send(new RemoveCommand(userId, roleId), ct);
        return Results.Ok(new { message = RoleEndpointConst.Messages.RoleRemoved });
    }
}
