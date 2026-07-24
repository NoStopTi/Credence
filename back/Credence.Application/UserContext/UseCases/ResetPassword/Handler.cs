using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.Settings;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace Credence.Application.UserContext.UseCases.ResetPassword;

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
