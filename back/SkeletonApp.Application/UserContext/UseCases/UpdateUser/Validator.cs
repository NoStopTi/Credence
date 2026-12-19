using SkeletonApp.Application.UserContext.Validation;
using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.UpdateUser;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name).ValidUserName();
        RuleFor(x => x.Email).ValidEmail();
    }
}
