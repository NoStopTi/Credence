using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.RevokeClient;

public sealed record Command(Guid ClientId) : ICommand;
