using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.Settings;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace SkeletonApp.Application.UserContext.UseCases.ResetPassword;

public sealed class Handler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork,
    IOptions<LoginPolicySettings> loginPolicyOptions) : ICommandHandler<Command>
{
    private readonly LoginPolicySettings _loginPolicy = loginPolicyOptions.Value;

    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByPasswordResetTokenAsync(request.Token, cancellationToken)
            ?? throw new InvalidPasswordResetTokenException(UserExceptionsConst.PasswordResetTokenInvalid);

        var newPasswordHash = passwordHasher.Hash(request.NewPassword);
        var newExpiresAt = DateTime.UtcNow.AddDays(_loginPolicy.PasswordExpirationDays);

        user.CompletePasswordReset(request.Token, newPasswordHash, newExpiresAt);
        await unitOfWork.CommitAsync();

        return Result.Success();
    }
}
