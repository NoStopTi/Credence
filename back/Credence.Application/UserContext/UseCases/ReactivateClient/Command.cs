using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ReactivateClient;

public sealed record Command(Guid ClientId) : ICommand;
