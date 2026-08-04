using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ProvisionClient;

/// <summary>
/// ClientSecret só é retornado nesta resposta — não é recuperável depois (apenas o hash é persistido).
/// </summary>
public sealed record Response(Guid Id, string ClientId, string ClientSecret, string Name, IReadOnlyList<string> PermissionCodes) : ICommandResponse;
