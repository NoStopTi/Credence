using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.Settings;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace Credence.Application.UserContext.UseCases.SetupTwoFactor;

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
