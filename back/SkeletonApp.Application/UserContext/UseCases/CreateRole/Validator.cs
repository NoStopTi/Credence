using SkeletonApp.Application.UserContext.Validation;
using SkeletonApp.Application.UserContext.Validation.ValidationConsts;
using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.CreateRole;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name).ValidRoleName();

        RuleFor(x => x.PermissionCodes)
            .NotEmpty().WithMessage(UserFieldValidatorConst.PermissionCodes.Required);
    }
}
