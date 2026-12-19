using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.VerifyTwoFactor;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.TemporaryToken).NotEmpty().WithMessage(VerifyTwoFactorValidatorConst.TemporaryTokenRequired);
        RuleFor(x => x.Code).NotEmpty().WithMessage(VerifyTwoFactorValidatorConst.CodeRequired);
    }
}
