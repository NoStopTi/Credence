using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.GetUser;

public sealed record Query(Guid UserId) : IQuery<Response>;
