using Credence.Domain.UserContext.Constants;
using FluentValidation;

namespace Credence.Application.UserContext.UseCases.Register;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(RegisterValidatorConst.Name.Required)
            .MinimumLength(UserConst.Name.MinLength).WithMessage(RegisterValidatorConst.Name.MinLength)
            .MaximumLength(UserConst.Name.MaxLength).WithMessage(RegisterValidatorConst.Name.MaxLength);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage(RegisterValidatorConst.Email.Required)
            .MaximumLength(UserConst.Email.MaxLength).WithMessage(RegisterValidatorConst.Email.MaxLength)
            .Matches(UserConst.Email.Pattern).WithMessage(RegisterValidatorConst.Email.Invalid);

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage(RegisterValidatorConst.Password.Required)
            .MinimumLength(UserConst.Password.MinLength).WithMessage(RegisterValidatorConst.Password.MinLength)
            .MaximumLength(UserConst.Password.MaxLength).WithMessage(RegisterValidatorConst.Password.MaxLength)
            .Matches(UserConst.Password.UppercasePattern).WithMessage(RegisterValidatorConst.Password.RequiresUppercase)
            .Matches(UserConst.Password.LowercasePattern).WithMessage(RegisterValidatorConst.Password.RequiresLowercase)
            .Matches(UserConst.Password.DigitPattern).WithMessage(RegisterValidatorConst.Password.RequiresDigit)
            .Matches(UserConst.Password.SpecialCharPattern).WithMessage(RegisterValidatorConst.Password.RequiresSpecialChar);
    }
}
