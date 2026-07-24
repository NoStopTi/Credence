using Credence.Api.Authorization;
using Credence.Application.SharedContext.Mediator;
using Microsoft.AspNetCore.Mvc;
using CreateClientCommand = Credence.Application.UserContext.UseCases.CreateClient.Command;

namespace Credence.Api.Endpoints;

public static class ClientEndpoints
{
    public static void MapClientEndpoints(this WebApplication app)
    {
        var clients = app.MapGroup(ClientEndpointConst.Routes.Group)
            .WithTags(ClientEndpointConst.Tags.Clients)
            .RequireAuthorization(AuthorizationPolicyConst.IdentityAdmin);

        clients.MapPost(string.Empty, HandleCreateClient);
    }

    private static async Task<IResult> HandleCreateClient(
        [FromBody] CreateClientCommand command, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Results.Created($"{ClientEndpointConst.Routes.Group}/{result.Value.Id}", result.Value);
    }
}
