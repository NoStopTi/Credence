using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.UseCases.Login;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.RefreshToken;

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
