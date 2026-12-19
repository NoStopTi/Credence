using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.Security;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.Settings;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace SkeletonApp.Application.UserContext.UseCases.ResetUserPassword;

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
