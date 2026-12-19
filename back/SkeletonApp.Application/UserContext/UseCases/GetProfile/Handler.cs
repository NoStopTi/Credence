using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.GetProfile;

public sealed class Handler(IUserRepository userRepository) : IQueryHandler<Query, Response>
{
    public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        return Result.Success(new Response(
            user.Id,
            user.Name.Value,
            user.Email.Address,
            user.IsEmailConfirmed,
            user.TwoFactorEnabled,
            user.PasswordExpiresAt,
            user.IsPasswordExpired(DateTime.UtcNow),
            user.CreatedAt,
            user.LastLoginAt,
            [.. user.Roles.Select(r => r.Name.Value)],
            user.EffectivePermissionCodes()));
    }
}
