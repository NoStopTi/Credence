using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.ConfirmTwoFactor;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Secret).NotEmpty().WithMessage(ConfirmTwoFactorValidatorConst.SecretRequired);
        RuleFor(x => x.Code).NotEmpty().WithMessage(ConfirmTwoFactorValidatorConst.CodeRequired);
    }
}
