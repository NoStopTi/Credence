using SkeletonApp.Domain.SharedContext.Security;
using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.UseCases.Login;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.VerifyTwoFactor;

public sealed class Handler(
    IUserRepository userRepository,
    IJwtService jwtService,
    ITwoFactorService twoFactorService,
    IUnitOfWork unitOfWork,
    IEncryptionKeyProvider encryptionKeys) : ICommandHandler<Command, Response>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        if (!user.IsTwoFactorTemporaryTokenValid(request.TemporaryToken, DateTime.UtcNow))
            throw new InvalidTwoFactorSessionException(UserExceptionsConst.TwoFactorTemporaryTokenInvalid);

        if (!twoFactorService.ValidateCode(user.TwoFactorSecret!.Decrypt(encryptionKeys), request.Code))
            throw new InvalidTwoFactorCodeException(UserExceptionsConst.TwoFactorCodeInvalid);

        var jwtToken = jwtService.Generate(user);
        user.SetRefreshToken(jwtToken.RefreshToken, jwtToken.RefreshTokenExpiresAt);
        user.ClearTwoFactorTemporaryToken();
        user.RecordSuccessfulLogin();
        await unitOfWork.CommitAsync();

        return Result.Success(new Response(
            user.Id, user.Email.Address, user.Name.Value,
            new UserToken(jwtToken.AccessToken, jwtToken.RefreshToken, jwtToken.ExpiresAt)));
    }
}
