using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.UseCases.Login;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.RefreshToken;

public sealed class Handler(
    IUserRepository userRepository,
    IJwtService jwtService,
    IUnitOfWork unitOfWork) : ICommandHandler<Command, Response>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByRefreshTokenAsync(request.Token, cancellationToken)
            ?? throw new InvalidRefreshTokenException(UserExceptionsConst.RefreshTokenInvalid);

        if (user.RefreshTokenExpiresAt < DateTime.UtcNow)
        {
            user.RevokeRefreshToken();
            await unitOfWork.CommitAsync();
            throw new InvalidRefreshTokenException(UserExceptionsConst.RefreshTokenInvalid);
        }

        if (user.IsLocked(DateTime.UtcNow))
            throw new UserLockedException(UserExceptionsConst.UserPermanentlyLocked);

        var jwtToken = jwtService.Generate(user);
        user.SetRefreshToken(jwtToken.RefreshToken, jwtToken.RefreshTokenExpiresAt);
        await unitOfWork.CommitAsync();

        return Result.Success(new Response(
            new UserToken(jwtToken.AccessToken, jwtToken.RefreshToken, jwtToken.ExpiresAt)));
    }
}
