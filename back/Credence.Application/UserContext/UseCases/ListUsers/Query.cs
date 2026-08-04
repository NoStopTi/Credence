using Credence.Application.SharedContext.UseCases.Abstractions;

namespace Credence.Application.UserContext.UseCases.ListUsers;

public sealed record Query(string? Search, int Page, int PageSize) : IQuery<Response>;
