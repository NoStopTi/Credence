using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.CreateClient;

/// <summary>
/// ClientSecret só é retornado nesta resposta — não é recuperável depois (apenas o hash é persistido).
/// </summary>
public sealed record Response(Guid Id, string ClientId, string ClientSecret, string Name, IReadOnlyList<string> PermissionCodes) : ICommandResponse;
