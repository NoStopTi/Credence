using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Application.UserContext.UseCases.ListUsers;

public sealed class Handler(IUserRepository userRepository) : IQueryHandler<Query, Response>
{
    public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
    {
        var page = request.Page < UserConst.Paging.FirstPage ? UserConst.Paging.FirstPage : request.Page;
        var pageSize = request.PageSize is < 1 or > UserConst.Paging.MaxPageSize
            ? UserConst.Paging.DefaultPageSize
            : request.PageSize;

        var (items, totalCount) = await userRepository.SearchAsync(
            request.Search, request.RoleId, page, pageSize, cancellationToken);

        var userItems = items.Select(u => new UserItem(
            u.Id,
            u.Name.Value,
            u.Email.Address,
            u.Status.ToString(),
            u.IsManuallyLocked,
            u.LockReason,
            u.TwoFactorEnabled,
            u.IsEmailConfirmed,
            u.CreatedAt,
            u.LastLoginAt,
            [.. u.Roles.Select(r => new UserRoleItem(r.Id, r.Name.Value))]))
            .ToList();

        return Result.Success(new Response(userItems, totalCount, page, pageSize));
    }
}
