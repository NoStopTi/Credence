using FluentValidation;

namespace Credence.Application.UserContext.UseCases.CreateClient;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(CreateClientValidatorConst.Name.Required)
            .MaximumLength(100).WithMessage(CreateClientValidatorConst.Name.MaxLength);

        RuleFor(x => x.PermissionCodes)
            .NotEmpty().WithMessage(CreateClientValidatorConst.PermissionCodes.Required);
    }
}
