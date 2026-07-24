using FluentValidation;

namespace Credence.Application.UserContext.UseCases.CreateRole;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(CreateRoleValidatorConst.Name.Required)
            .MaximumLength(100).WithMessage(CreateRoleValidatorConst.Name.MaxLength);

        RuleFor(x => x.PermissionCodes)
            .NotEmpty().WithMessage(CreateRoleValidatorConst.PermissionCodes.Required);
    }
}
