using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ProvisionClient;

public sealed record Command(string Name, IReadOnlyList<string> PermissionCodes) : ICommand<Response>;
