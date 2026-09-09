using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.UpdateProfile;

public sealed record Response(Guid UserId, string Name) : ICommandResponse;
