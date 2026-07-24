using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.Register;

public sealed record Response(Guid UserId, string Email, string Name) : ICommandResponse;
