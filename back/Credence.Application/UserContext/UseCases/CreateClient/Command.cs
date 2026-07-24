using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.CreateClient;

public sealed record Command(string Name, IReadOnlyList<string> PermissionCodes) : ICommand<Response>;
