using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;

namespace Credence.Application.UserContext.UseCases.ConfirmTwoFactor;

public sealed class Handler(
    IUserRepository userRepository,
    ITwoFactorService twoFactorService,
    IUnitOfWork unitOfWork) : ICommandHandler<Command>
{
    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        if (!twoFactorService.ValidateCode(request.Secret, request.Code))
            throw new InvalidTwoFactorCodeException(UserExceptionsConst.TwoFactorCodeInvalid);

        user.EnableTwoFactor(request.Secret);
        await unitOfWork.CommitAsync();

        return Result.Success();
    }
}
