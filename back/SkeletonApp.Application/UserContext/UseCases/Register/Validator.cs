using SkeletonApp.Application.UserContext.Validation;
using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.Register;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name).ValidUserName();
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).ValidPassword();
    }
}
