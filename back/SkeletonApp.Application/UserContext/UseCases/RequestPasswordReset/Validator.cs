using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.RequestPasswordReset;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage(RequestPasswordResetValidatorConst.EmailRequired)
            .EmailAddress().WithMessage(RequestPasswordResetValidatorConst.EmailInvalid);
    }
}
