using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ListUsers;

public sealed record Query(string? Search, Guid? RoleId, int Page, int PageSize) : IQuery<Response>;
