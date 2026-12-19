using SkeletonApp.Api.Extensions;
using SkeletonApp.Application.SharedContext.Mediator;
using SkeletonApp.Domain.UserContext.Constants;
using Microsoft.AspNetCore.Mvc;
using ConfirmEmailCommand = SkeletonApp.Application.UserContext.UseCases.ConfirmUserEmail.Command;
using CreateUserCommand = SkeletonApp.Application.UserContext.UseCases.CreateUser.Command;
using DeleteUserCommand = SkeletonApp.Application.UserContext.UseCases.DeleteUser.Command;
using DisableTwoFactorCommand = SkeletonApp.Application.UserContext.UseCases.DisableUserTwoFactor.Command;
using GetUserQuery = SkeletonApp.Application.UserContext.UseCases.GetUser.Query;
using ListUsersQuery = SkeletonApp.Application.UserContext.UseCases.ListUsers.Query;
using LockCommand = SkeletonApp.Application.UserContext.UseCases.LockUser.Command;
using ResendConfirmationCommand = SkeletonApp.Application.UserContext.UseCases.ResendEmailConfirmation.Command;
using ResetPasswordCommand = SkeletonApp.Application.UserContext.UseCases.ResetUserPassword.Command;
using RevokeSessionsCommand = SkeletonApp.Application.UserContext.UseCases.RevokeUserSessions.Command;
using SetRolesCommand = SkeletonApp.Application.UserContext.UseCases.SetUserRoles.Command;
using UnlockCommand = SkeletonApp.Application.UserContext.UseCases.UnlockUser.Command;
using UpdateUserCommand = SkeletonApp.Application.UserContext.UseCases.UpdateUser.Command;

namespace SkeletonApp.Api.Endpoints;

/// <summary>
/// Administração de usuários. Todo o grupo exige a permissão identity.admin — nenhuma destas
/// operações pode ficar acessível a um usuário autenticado comum.
/// </summary>
public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this WebApplication app)
    {
        var group = app.MapGroup(AdminEndpointConst.Routes.Group)
            .WithTags(AdminEndpointConst.Tags.Admin)
            .RequireAuthorization(PermissionsConst.Identity.Admin);

        group.MapGet(AdminEndpointConst.Routes.List, HandleList);
        group.MapGet(AdminEndpointConst.Routes.Item, HandleGet);
        group.MapPost(AdminEndpointConst.Routes.Create, HandleCreate);
        group.MapPut(AdminEndpointConst.Routes.Item, HandleUpdate);
        group.MapDelete(AdminEndpointConst.Routes.Item, HandleDelete);
        group.MapPut(AdminEndpointConst.Routes.Roles, HandleSetRoles);
        group.MapPost(AdminEndpointConst.Routes.Lock, HandleLock);
        group.MapPost(AdminEndpointConst.Routes.Unlock, HandleUnlock);
        group.MapPost(AdminEndpointConst.Routes.ResetPassword, HandleResetPassword);
        group.MapPost(AdminEndpointConst.Routes.ResendConfirmation, HandleResendConfirmation);
        group.MapPost(AdminEndpointConst.Routes.ConfirmEmail, HandleConfirmEmail);
        group.MapPost(AdminEndpointConst.Routes.RevokeSessions, HandleRevokeSessions);
        group.MapDelete(AdminEndpointConst.Routes.DisableTwoFactor, HandleDisableTwoFactor);
    }

    private static async Task<IResult> HandleList(
        string? search, Guid? roleId, int page, int pageSize, ISender sender, CancellationToken ct)
    {
        var query = new ListUsersQuery(
            search,
            roleId,
            page == 0 ? UserConst.Paging.FirstPage : page,
            pageSize == 0 ? UserConst.Paging.DefaultPageSize : pageSize);

        var result = await sender.Send(query, ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleGet(Guid id, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new GetUserQuery(id), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleCreate(
        [FromBody] CreateUserCommand command, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Results.Created($"{AdminEndpointConst.Routes.UserLocation}{result.Value.UserId}", result.Value);
    }

    private static async Task<IResult> HandleUpdate(
        Guid id, [FromBody] UpdateRequest request, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new UpdateUserCommand(id, request.Name, request.Email), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleDelete(
        Guid id, HttpContext ctx, ISender sender, CancellationToken ct)
    {
        await sender.Send(new DeleteUserCommand(id, ctx.RequireUserId()), ct);
        return Results.Ok(new { message = AdminEndpointConst.Messages.UserDeleted });
    }

    private static async Task<IResult> HandleSetRoles(
        Guid id, [FromBody] SetRolesRequest request, HttpContext ctx, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new SetRolesCommand(id, request.RoleIds, ctx.RequireUserId()), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleLock(
        Guid id, [FromBody] LockRequest request, HttpContext ctx, ISender sender, CancellationToken ct)
    {
        await sender.Send(new LockCommand(id, request.Reason, ctx.RequireUserId()), ct);
        return Results.Ok(new { message = AdminEndpointConst.Messages.UserLocked });
    }

    private static async Task<IResult> HandleUnlock(Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new UnlockCommand(id), ct);
        return Results.Ok(new { message = AdminEndpointConst.Messages.UserUnlocked });
    }

    private static async Task<IResult> HandleResetPassword(
        Guid id, [FromBody] ResetPasswordRequest request, ISender sender, CancellationToken ct)
    {
        var command = new ResetPasswordCommand(id, request.NewPassword, request.RequireChangeOnNextLogin);
        var result = await sender.Send(command, ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleResendConfirmation(Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new ResendConfirmationCommand(id), ct);
        return Results.Ok(new { message = AdminEndpointConst.Messages.ConfirmationResent });
    }

    private static async Task<IResult> HandleConfirmEmail(Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new ConfirmEmailCommand(id), ct);
        return Results.Ok(new { message = AdminEndpointConst.Messages.EmailConfirmed });
    }

    private static async Task<IResult> HandleRevokeSessions(Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new RevokeSessionsCommand(id), ct);
        return Results.Ok(new { message = AdminEndpointConst.Messages.SessionsRevoked });
    }

    private static async Task<IResult> HandleDisableTwoFactor(Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new DisableTwoFactorCommand(id), ct);
        return Results.Ok(new { message = AdminEndpointConst.Messages.TwoFactorDisabled });
    }

    private sealed record LockRequest(string Reason);
    private sealed record UpdateRequest(string Name, string Email);
    private sealed record SetRolesRequest(IReadOnlyList<Guid> RoleIds);
    private sealed record ResetPasswordRequest(string? NewPassword, bool RequireChangeOnNextLogin);
}
