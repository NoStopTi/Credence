using SkeletonApp.Application.UserContext.Validation;
using SkeletonApp.Application.UserContext.Validation.ValidationConsts;
using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.CreateClient;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name).ValidClientName();

        RuleFor(x => x.PermissionCodes)
            .NotEmpty().WithMessage(UserFieldValidatorConst.PermissionCodes.Required);
    }
}
