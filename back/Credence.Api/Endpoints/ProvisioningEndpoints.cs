using Credence.Api.Authorization;
using Credence.Application.SharedContext.Mediator;
using Microsoft.AspNetCore.Mvc;
using ProvisionClientCommand = Credence.Application.UserContext.UseCases.ProvisionClient.Command;

namespace Credence.Api.Endpoints;

/// <summary>
/// Autoprovisionamento de máquina: um Client com a permissão clients.provision (compartilhado
/// entre instalações de um agente, ex.: Conductor.Ws) usa este endpoint para criar seu próprio
/// Client dedicado, sem precisar de credencial humana. Policy separada de IdentityAdmin — ver
/// docs/ARCHITECTURE.md.
/// </summary>
public static class ProvisioningEndpoints
{
    public static void MapProvisioningEndpoints(this WebApplication app)
    {
        var group = app.MapGroup(ProvisioningEndpointConst.Routes.Group)
            .WithTags(ProvisioningEndpointConst.Tags.Provisioning)
            .RequireAuthorization(AuthorizationPolicyConst.ClientsProvision);

        group.MapPost(string.Empty, HandleProvisionClient);
    }

    private static async Task<IResult> HandleProvisionClient(
        [FromBody] ProvisionClientCommand command, ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Results.Created($"{ClientEndpointConst.Routes.Group}/{result.Value.Id}", result.Value);
    }
}
