using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Application.SharedContext.Mediator;
using Microsoft.AspNetCore.Mvc;
using CreateClientCommand = SkeletonApp.Application.UserContext.UseCases.CreateClient.Command;
using DeleteClientCommand = SkeletonApp.Application.UserContext.UseCases.DeleteClient.Command;
using ListClientsQuery = SkeletonApp.Application.UserContext.UseCases.ListClients.Query;
using ReactivateCommand = SkeletonApp.Application.UserContext.UseCases.ReactivateClient.Command;
using RevokeCommand = SkeletonApp.Application.UserContext.UseCases.RevokeClient.Command;
using RotateSecretCommand = SkeletonApp.Application.UserContext.UseCases.RotateClientSecret.Command;
using UpdateClientCommand = SkeletonApp.Application.UserContext.UseCases.UpdateClient.Command;

namespace SkeletonApp.Api.Endpoints;

public static class ClientEndpoints
{
    public static void MapClientEndpoints(this WebApplication app)
    {
        var clients = app.MapGroup(ClientEndpointConst.Routes.Group)
            .WithTags(ClientEndpointConst.Tags.Clients)
            .RequireAuthorization(PermissionsConst.Identity.Admin);

        clients.MapGet(string.Empty, HandleListClients);
        clients.MapPost(string.Empty, HandleCreateClient);
        clients.MapPut(ClientEndpointConst.Routes.Item, HandleUpdateClient);
        clients.MapDelete(ClientEndpointConst.Routes.Item, HandleDeleteClient);
        clients.MapPost(ClientEndpointConst.Routes.Revoke, HandleRevokeClient);
        clients.MapPost(ClientEndpointConst.Routes.Reactivate, HandleReactivateClient);
        clients.MapPost(ClientEndpointConst.Routes.RotateSecret, HandleRotateSecret);
    }

    private static async Task<IResult> HandleListClients(ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new ListClientsQuery(), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleCreateClient(
        [FromBody] CreateClientCommand command, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Results.Created($"{ClientEndpointConst.Routes.Group}/{result.Value.Id}", result.Value);
    }

    private static async Task<IResult> HandleUpdateClient(
        Guid id, [FromBody] UpdateClientRequest request, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new UpdateClientCommand(id, request.Name, request.PermissionCodes), ct);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> HandleDeleteClient(Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new DeleteClientCommand(id), ct);
        return Results.Ok(new { message = ClientEndpointConst.Messages.ClientDeleted });
    }

    private static async Task<IResult> HandleRevokeClient(Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new RevokeCommand(id), ct);
        return Results.Ok(new { message = ClientEndpointConst.Messages.ClientRevoked });
    }

    private static async Task<IResult> HandleReactivateClient(Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new ReactivateCommand(id), ct);
        return Results.Ok(new { message = ClientEndpointConst.Messages.ClientReactivated });
    }

    private static async Task<IResult> HandleRotateSecret(Guid id, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new RotateSecretCommand(id), ct);
        return Results.Ok(result.Value);
    }

    private sealed record UpdateClientRequest(string Name, IReadOnlyList<string> PermissionCodes);
}
