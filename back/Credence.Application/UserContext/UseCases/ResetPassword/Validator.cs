using Credence.Domain.UserContext.Constants;
using FluentValidation;

namespace Credence.Application.UserContext.UseCases.ResetPassword;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Token).NotEmpty().WithMessage(ResetPasswordValidatorConst.TokenRequired);

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage(ResetPasswordValidatorConst.Password.Required)
            .MinimumLength(UserConst.Password.MinLength).WithMessage(ResetPasswordValidatorConst.Password.MinLength)
            .MaximumLength(UserConst.Password.MaxLength).WithMessage(ResetPasswordValidatorConst.Password.MaxLength)
            .Matches(UserConst.Password.UppercasePattern).WithMessage(ResetPasswordValidatorConst.Password.RequiresUppercase)
            .Matches(UserConst.Password.LowercasePattern).WithMessage(ResetPasswordValidatorConst.Password.RequiresLowercase)
            .Matches(UserConst.Password.DigitPattern).WithMessage(ResetPasswordValidatorConst.Password.RequiresDigit)
            .Matches(UserConst.Password.SpecialCharPattern).WithMessage(ResetPasswordValidatorConst.Password.RequiresSpecialChar);
    }
}
