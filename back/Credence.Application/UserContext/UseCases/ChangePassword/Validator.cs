using Credence.Application.UserContext.Validation;
using FluentValidation;

namespace Credence.Application.UserContext.UseCases.ChangePassword;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage(ChangePasswordValidatorConst.CurrentPasswordRequired);

        RuleFor(x => x.NewPassword).ValidPassword();
    }
}
