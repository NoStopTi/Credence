using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;

namespace Credence.Application.UserContext.UseCases.ListUsers;

public sealed class Handler(IUserRepository userRepository) : IQueryHandler<Query, Response>
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > MaxPageSize ? DefaultPageSize : request.PageSize;

        var (items, totalCount) = await userRepository.SearchAsync(request.Search, page, pageSize, cancellationToken);

        var userItems = items.Select(u => new UserItem(
            u.Id,
            u.Name,
            u.Email.Address,
            u.Status.ToString(),
            u.IsManuallyLocked,
            u.LockReason,
            u.TwoFactorEnabled,
            u.IsEmailConfirmed,
            u.CreatedAt,
            u.LastLoginAt,
            [.. u.Roles.Select(r => new UserRoleItem(r.Id, r.Name))]))
            .ToList();

        return Result.Success(new Response(userItems, totalCount, page, pageSize));
    }
}
