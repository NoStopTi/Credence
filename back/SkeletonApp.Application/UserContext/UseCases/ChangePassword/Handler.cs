using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.Settings;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace SkeletonApp.Application.UserContext.UseCases.ChangePassword;

public sealed class Handler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork,
    IOptions<LoginPolicySettings> loginPolicyOptions) : ICommandHandler<Command>
{
    private readonly LoginPolicySettings _loginPolicy = loginPolicyOptions.Value;

    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            throw new InvalidCurrentPasswordException(UserExceptionsConst.CurrentPasswordInvalid);

        if (passwordHasher.Verify(request.NewPassword, user.PasswordHash))
            throw new InvalidCurrentPasswordException(UserExceptionsConst.NewPasswordSameAsCurrent);

        // ChangePassword revoga o refresh token: quem trocou a senha refaz o login, e uma
        // sessão aberta em outro dispositivo com a senha antiga deixa de ser renovável.
        user.ChangePassword(
            passwordHasher.Hash(request.NewPassword),
            DateTime.UtcNow.AddDays(_loginPolicy.PasswordExpirationDays));

        await unitOfWork.CommitAsync();

        return Result.Success();
    }
}
