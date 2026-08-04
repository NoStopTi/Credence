using Credence.Api.Authorization;
using Credence.Application.SharedContext.Mediator;
using Microsoft.AspNetCore.Mvc;
using CreateClientCommand = Credence.Application.UserContext.UseCases.CreateClient.Command;
using ListClientsQuery = Credence.Application.UserContext.UseCases.ListClients.Query;
using ReactivateCommand = Credence.Application.UserContext.UseCases.ReactivateClient.Command;
using RevokeCommand = Credence.Application.UserContext.UseCases.RevokeClient.Command;

namespace Credence.Api.Endpoints;

public static class ClientEndpoints
{
    public static void MapClientEndpoints(this WebApplication app)
    {
        var clients = app.MapGroup(ClientEndpointConst.Routes.Group)
            .WithTags(ClientEndpointConst.Tags.Clients)
            .RequireAuthorization(AuthorizationPolicyConst.IdentityAdmin);

        clients.MapGet(string.Empty, HandleListClients);
        clients.MapPost(string.Empty, HandleCreateClient);
        clients.MapPost(ClientEndpointConst.Routes.Revoke, HandleRevokeClient);
        clients.MapPost(ClientEndpointConst.Routes.Reactivate, HandleReactivateClient);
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

    private static async Task<IResult> HandleRevokeClient(
        Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new RevokeCommand(id), ct);
        return Results.Ok(new { message = ClientEndpointConst.Messages.ClientRevoked });
    }

    private static async Task<IResult> HandleReactivateClient(
        Guid id, ISender sender, CancellationToken ct)
    {
        await sender.Send(new ReactivateCommand(id), ct);
        return Results.Ok(new { message = ClientEndpointConst.Messages.ClientReactivated });
    }
}
