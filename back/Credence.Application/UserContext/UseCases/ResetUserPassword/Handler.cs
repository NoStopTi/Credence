using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.Security;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.Settings;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace Credence.Application.UserContext.UseCases.ResetUserPassword;

public sealed class Handler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork,
    IOptions<LoginPolicySettings> loginPolicyOptions) : ICommandHandler<Command, Response>
{
    private readonly LoginPolicySettings _loginPolicy = loginPolicyOptions.Value;

    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        var generatedPassword = string.IsNullOrWhiteSpace(request.NewPassword)
            ? SecureTokenGenerator.GenerateTemporaryPassword()
            : null;

        var rawPassword = generatedPassword ?? request.NewPassword!;

        // Uma senha já expirada é exatamente o que o fluxo de login existente reconhece para
        // exigir a troca — não é preciso um campo novo só para "trocar no próximo login".
        var expiresAt = request.RequireChangeOnNextLogin
            ? DateTime.UtcNow
            : DateTime.UtcNow.AddDays(_loginPolicy.PasswordExpirationDays);

        user.ChangePassword(passwordHasher.Hash(rawPassword), expiresAt);
        user.Unlock();

        await unitOfWork.CommitAsync();

        return Result.Success(new Response(user.Id, generatedPassword, user.PasswordExpiresAt));
    }
}
