using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.Settings;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace Credence.Application.UserContext.UseCases.ChangePassword;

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
