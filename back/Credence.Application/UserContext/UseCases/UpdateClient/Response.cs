using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.UpdateClient;

public sealed record Response(Guid Id, string ClientId, string Name, IReadOnlyList<string> PermissionCodes) : ICommandResponse;
