using SkeletonApp.Domain.SharedContext.Security;
using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;

namespace SkeletonApp.Application.UserContext.UseCases.DisableTwoFactor;

public sealed class Handler(
    IUserRepository userRepository,
    ITwoFactorService twoFactorService,
    IUnitOfWork unitOfWork,
    IEncryptionKeyProvider encryptionKeys) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        if (!user.TwoFactorEnabled)
            throw new InvalidTwoFactorCodeException(UserExceptionsConst.TwoFactorNotEnabled);

        if (!twoFactorService.ValidateCode(user.TwoFactorSecret!.Decrypt(encryptionKeys), request.Code))
            throw new InvalidTwoFactorCodeException(UserExceptionsConst.TwoFactorCodeInvalid);

        user.DisableTwoFactor();
        await unitOfWork.CommitAsync();

        return Result.Success();
    }
}
