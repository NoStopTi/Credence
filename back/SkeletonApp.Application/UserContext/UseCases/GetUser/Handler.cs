using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.GetUser;

public sealed class Handler(IUserRepository userRepository) : IQueryHandler<Query, Response>
{
    public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        var now = DateTime.UtcNow;

        return Result.Success(new Response(
            user.Id,
            user.Name.Value,
            user.Email.Address,
            user.Status.ToString(),
            user.IsManuallyLocked,
            user.LockReason,
            user.LockedUntil,
            user.FailedLoginAttempts,
            user.TwoFactorEnabled,
            user.IsEmailConfirmed,
            user.PasswordExpiresAt,
            user.IsPasswordExpired(now),
            user.RefreshTokenExpiresAt > now,
            user.CreatedAt,
            user.LastLoginAt,
            [.. user.Roles.Select(r => new UserRoleDetail(r.Id, r.Name.Value, [.. r.Permissions.Select(p => p.Code)]))],
            user.EffectivePermissionCodes()));
    }
}
