using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.Settings;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace SkeletonApp.Application.UserContext.UseCases.Login;

public sealed class Handler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtService jwtService,
    ITwoFactorService twoFactorService,
    IUnitOfWork unitOfWork,
    IOptions<LoginPolicySettings> loginPolicyOptions,
    IOptions<TwoFactorSettings> twoFactorOptions) : ICommandHandler<Command, Response>
{
    private readonly LoginPolicySettings _loginPolicy = loginPolicyOptions.Value;
    private readonly TwoFactorSettings _twoFactor = twoFactorOptions.Value;

    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByEmailAsync(request.Email, cancellationToken)
            ?? throw new InvalidCredentialsException(UserExceptionsConst.InvalidCredentials);

        if (user.IsTemporaryLockExpired(DateTime.UtcNow))
            user.Unlock();

        if (user.IsLocked(DateTime.UtcNow))
        {
            var message = user.IsManuallyLocked
                ? UserExceptionsConst.UserPermanentlyLocked
                : UserExceptionsConst.UserTemporarilyLocked;
            throw new UserLockedException(message);
        }

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.RecordFailedLogin(_loginPolicy.MaxFailedAttempts, _loginPolicy.LockoutDurationMinutes);
            await unitOfWork.CommitAsync();
            throw new InvalidCredentialsException(UserExceptionsConst.InvalidCredentials);
        }

        if (!user.IsEmailConfirmed)
            throw new EmailNotConfirmedException(UserExceptionsConst.EmailNotConfirmed);

        if (user.IsPasswordExpired(DateTime.UtcNow))
            throw new PasswordExpiredException(UserExceptionsConst.PasswordExpired);

        if (user.TwoFactorEnabled)
        {
            var tempToken = twoFactorService.GenerateTemporaryToken();
            var tempExpiry = DateTime.UtcNow.AddMinutes(_twoFactor.TemporaryTokenExpirationMinutes);
            user.SetTwoFactorTemporaryToken(tempToken, tempExpiry);
            await unitOfWork.CommitAsync();

            return Result.Success(new Response(
                user.Id, user.Email.Address, user.Name.Value,
                Token: null,
                RequiresTwoFactor: true,
                TwoFactorTemporaryToken: tempToken));
        }

        var jwtToken = jwtService.Generate(user);
        user.SetRefreshToken(jwtToken.RefreshToken, jwtToken.RefreshTokenExpiresAt);
        user.RecordSuccessfulLogin();
        await unitOfWork.CommitAsync();

        return Result.Success(new Response(
            user.Id, user.Email.Address, user.Name.Value,
            Token: new UserToken(jwtToken.AccessToken, jwtToken.RefreshToken, jwtToken.ExpiresAt),
            RequiresTwoFactor: false,
            TwoFactorTemporaryToken: null));
    }
}
