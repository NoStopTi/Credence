using SkeletonApp.Application.SharedContext.UseCases.Abstractions;

namespace SkeletonApp.Application.UserContext.UseCases.ListUsers;

public sealed record Query(string? Search, Guid? RoleId, int Page, int PageSize) : IQuery<Response>;
