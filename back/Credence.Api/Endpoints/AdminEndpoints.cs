using Credence.Api.Authorization;
using Credence.Application.SharedContext.Mediator;
using Microsoft.AspNetCore.Mvc;
using ListUsersQuery = Credence.Application.UserContext.UseCases.ListUsers.Query;
using LockCommand = Credence.Application.UserContext.UseCases.LockUser.Command;
using UnlockCommand = Credence.Application.UserContext.UseCases.UnlockUser.Command;

namespace Credence.Api.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this WebApplication app)
    {
        var group = app.MapGroup(AdminEndpointConst.Routes.Group)
            .WithTags(AdminEndpointConst.Tags.Admin)
            .RequireAuthorization(AuthorizationPolicyConst.IdentityAdmin);

        group.MapGet(AdminEndpointConst.Routes.List, HandleList);
        group.MapPost(AdminEndpointConst.Routes.Lock, HandleLock);
        group.MapPost(AdminEndpointConst.Routes.Unlock, HandleUnlock);
    }

    private static async Task<IResult> HandleList(
        string? search, int page, int pageSize, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new ListUsersQuery(search, page == 0 ? 1 : page, pageSize == 0 ? 20 : pageSize), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleLock(
        Guid id, [FromBody] LockRequest request, ISender sender, CancellationToken ct)
    {
        await sender.Send(new LockCommand(id, request.Reason), ct);
        return Results.Ok(new { message = AdminEndpointConst.Messages.UserLocked });
    }

    private static async Task<IResult> HandleUnlock(
        Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new UnlockCommand(id), ct);
        return Results.Ok(new { message = AdminEndpointConst.Messages.UserUnlocked });
    }

    private sealed record LockRequest(string Reason);
}
