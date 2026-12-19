using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.ConfirmEmail;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage(ConfirmEmailValidatorConst.TokenRequired);
    }
}
