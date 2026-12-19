using SkeletonApp.Api.Extensions;
using SkeletonApp.Application.SharedContext.Mediator;
using Microsoft.AspNetCore.Mvc;
using ChangePasswordCommand = SkeletonApp.Application.UserContext.UseCases.ChangePassword.Command;
using GetProfileQuery = SkeletonApp.Application.UserContext.UseCases.GetProfile.Query;
using LogoutCommand = SkeletonApp.Application.UserContext.UseCases.Logout.Command;
using UpdateProfileCommand = SkeletonApp.Application.UserContext.UseCases.UpdateProfile.Command;

namespace SkeletonApp.Api.Endpoints;

/// <summary>
/// Autoatendimento do usuário logado. O identificador sempre vem do token, nunca da rota ou do
/// corpo — assim nenhum destes endpoints pode ser apontado para a conta de outra pessoa.
/// </summary>
public static class ProfileEndpoints
{
    public static void MapProfileEndpoints(this WebApplication app)
    {
        var group = app.MapGroup(ProfileEndpointConst.Routes.Group)
            .WithTags(ProfileEndpointConst.Tags.Profile)
            .RequireAuthorization();

        group.MapGet(ProfileEndpointConst.Routes.Profile, HandleGetProfile);
        group.MapPut(ProfileEndpointConst.Routes.Profile, HandleUpdateProfile);
        group.MapPut(ProfileEndpointConst.Routes.Password, HandleChangePassword);
        group.MapPost(ProfileEndpointConst.Routes.Logout, HandleLogout);
    }

    private static async Task<IResult> HandleGetProfile(HttpContext ctx, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new GetProfileQuery(ctx.RequireUserId()), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleUpdateProfile(
        [FromBody] UpdateProfileRequest request, HttpContext ctx, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new UpdateProfileCommand(ctx.RequireUserId(), request.Name), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleChangePassword(
        [FromBody] ChangePasswordRequest request, HttpContext ctx, ISender sender, CancellationToken ct)
    {
        var command = new ChangePasswordCommand(ctx.RequireUserId(), request.CurrentPassword, request.NewPassword);
        await sender.Send(command, ct);
        return Results.Ok(new { message = ProfileEndpointConst.Messages.PasswordChanged });
    }

    private static async Task<IResult> HandleLogout(HttpContext ctx, ISender sender, CancellationToken ct)
    {
        await sender.Send(new LogoutCommand(ctx.RequireUserId()), ct);
        return Results.Ok(new { message = ProfileEndpointConst.Messages.LoggedOut });
    }

    private sealed record UpdateProfileRequest(string Name);
    private sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
}
