using Credence.Domain.SharedContext.Security;
using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.UseCases.Login;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.VerifyTwoFactor;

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
