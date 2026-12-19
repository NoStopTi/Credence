using SkeletonApp.Application.UserContext.Validation;
using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.ResetPassword;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Token).NotEmpty().WithMessage(ResetPasswordValidatorConst.TokenRequired);
        RuleFor(x => x.NewPassword).ValidPassword();
    }
}
