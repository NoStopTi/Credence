using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.Login;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage(LoginValidatorConst.EmailRequired);
        RuleFor(x => x.Password).NotEmpty().WithMessage(LoginValidatorConst.PasswordRequired);
    }
}
