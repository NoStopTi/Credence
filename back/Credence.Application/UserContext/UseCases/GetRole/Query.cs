using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.GetRole;

public sealed record Query(Guid RoleId) : IQuery<Response>;
