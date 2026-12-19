using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.Settings;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace SkeletonApp.Application.UserContext.UseCases.SetupTwoFactor;

public sealed class Handler(
    IUserRepository userRepository,
    ITwoFactorService twoFactorService,
    IOptions<AppIdentitySettings> appIdentity) : IQueryHandler<Query, Response>
{
    public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        if (user.TwoFactorEnabled)
            throw new InvalidTwoFactorCodeException(UserExceptionsConst.TwoFactorAlreadyEnabled);

        var setup = twoFactorService.GenerateSetup(user.Email.Address, appIdentity.Value.Name);

        return Result.Success(new Response(setup.Secret, setup.QrCodeUri));
    }
}
