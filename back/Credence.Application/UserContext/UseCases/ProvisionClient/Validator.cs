using FluentValidation;

namespace Credence.Application.UserContext.UseCases.ProvisionClient;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ProvisionClientValidatorConst.Name.Required)
            .MaximumLength(100).WithMessage(ProvisionClientValidatorConst.Name.MaxLength);

        RuleFor(x => x.PermissionCodes)
            .NotEmpty().WithMessage(ProvisionClientValidatorConst.PermissionCodes.Required);
    }
}
