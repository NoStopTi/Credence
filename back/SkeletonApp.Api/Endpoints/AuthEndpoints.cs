using SkeletonApp.Api.Extensions;
using SkeletonApp.Application.SharedContext.Mediator;
using Microsoft.AspNetCore.Mvc;
using ClientCredentialsCommand = SkeletonApp.Application.UserContext.UseCases.ClientCredentialsLogin.Command;
using ConfirmCommand = SkeletonApp.Application.UserContext.UseCases.ConfirmTwoFactor.Command;
using ConfirmEmailCommand = SkeletonApp.Application.UserContext.UseCases.ConfirmEmail.Command;
using DisableCommand = SkeletonApp.Application.UserContext.UseCases.DisableTwoFactor.Command;
using LoginCommand = SkeletonApp.Application.UserContext.UseCases.Login.Command;
using RefreshCommand = SkeletonApp.Application.UserContext.UseCases.RefreshToken.Command;
using RegisterCommand = SkeletonApp.Application.UserContext.UseCases.Register.Command;
using RequestResetCommand = SkeletonApp.Application.UserContext.UseCases.RequestPasswordReset.Command;
using ResetCommand = SkeletonApp.Application.UserContext.UseCases.ResetPassword.Command;
using SetupQuery = SkeletonApp.Application.UserContext.UseCases.SetupTwoFactor.Query;
using VerifyCommand = SkeletonApp.Application.UserContext.UseCases.VerifyTwoFactor.Command;

namespace SkeletonApp.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var auth = app.MapGroup(AuthEndpointConst.Routes.Group).WithTags(AuthEndpointConst.Tags.Auth);
        auth.MapPost(AuthEndpointConst.Routes.Register, HandleRegister);
        auth.MapPost(AuthEndpointConst.Routes.ConfirmEmail, HandleConfirmEmail);
        auth.MapPost(AuthEndpointConst.Routes.Login, HandleLogin);
        auth.MapPost(AuthEndpointConst.Routes.Token, HandleToken);
        auth.MapPost(AuthEndpointConst.Routes.Refresh, HandleRefresh);
        auth.MapPost(AuthEndpointConst.Routes.PasswordResetRequest, HandleRequestReset);
        auth.MapPost(AuthEndpointConst.Routes.PasswordReset, HandleReset);

        var twoFactor = app.MapGroup(AuthEndpointConst.Routes.TwoFactorGroup).WithTags(AuthEndpointConst.Tags.TwoFactor);
        twoFactor.MapGet(AuthEndpointConst.Routes.TwoFactorSetup, HandleSetup).RequireAuthorization();
        twoFactor.MapPost(AuthEndpointConst.Routes.TwoFactorConfirm, HandleConfirm).RequireAuthorization();
        twoFactor.MapPost(AuthEndpointConst.Routes.TwoFactorVerify, HandleVerify);
        twoFactor.MapDelete(AuthEndpointConst.Routes.TwoFactorDisable, HandleDisable).RequireAuthorization();
    }

    private static async Task<IResult> HandleRegister([FromBody] RegisterCommand command, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Results.Created($"{AuthEndpointConst.Routes.UserLocation}{result.Value.UserId}", result.Value);
    }

    private static async Task<IResult> HandleConfirmEmail(
        [FromBody] ConfirmEmailCommand command, ISender sender, CancellationToken ct)
    {
        await sender.Send(command, ct);
        return Results.Ok(new { message = AuthEndpointConst.Messages.EmailConfirmed });
    }

    private static async Task<IResult> HandleLogin(
        [FromBody] LoginCommand command, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleRefresh(
        [FromBody] RefreshCommand command, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleToken(
        [FromBody] TokenRequest request, ISender sender, CancellationToken ct)
    {
        if (request.GrantType != AuthEndpointConst.Messages.ClientCredentialsGrantType)
            return Results.BadRequest(new { error = "unsupported_grant_type" });

        var result = await sender.Send(new ClientCredentialsCommand(request.ClientId, request.ClientSecret), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleRequestReset(
        [FromBody] RequestResetCommand command, ISender sender, CancellationToken ct)
    {
        await sender.Send(command, ct);
        return Results.Ok(new { message = AuthEndpointConst.Messages.PasswordResetRequested });
    }

    private static async Task<IResult> HandleReset(
        [FromBody] ResetCommand command, ISender sender, CancellationToken ct)
    {
        await sender.Send(command, ct);
        return Results.Ok(new { message = AuthEndpointConst.Messages.PasswordReset });
    }

    private static async Task<IResult> HandleSetup(
        HttpContext ctx, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new SetupQuery(ctx.RequireUserId()), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleConfirm(
        [FromBody] ConfirmRequest req, HttpContext ctx, ISender sender, CancellationToken ct)
    {
        await sender.Send(new ConfirmCommand(ctx.RequireUserId(), req.Secret, req.Code), ct);
        return Results.Ok(new { message = AuthEndpointConst.Messages.TwoFactorEnabled });
    }

    private static async Task<IResult> HandleVerify(
        [FromBody] VerifyCommand command, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleDisable(
        [FromBody] DisableRequest req, HttpContext ctx, ISender sender, CancellationToken ct)
    {
        await sender.Send(new DisableCommand(ctx.RequireUserId(), req.Code), ct);
        return Results.Ok(new { message = AuthEndpointConst.Messages.TwoFactorDisabled });
    }

    private sealed record ConfirmRequest(string Secret, string Code);
    private sealed record DisableRequest(string Code);
    private sealed record TokenRequest(string GrantType, string ClientId, string ClientSecret);
}
