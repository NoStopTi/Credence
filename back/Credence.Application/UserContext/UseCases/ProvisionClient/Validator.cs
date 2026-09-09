using Credence.Application.UserContext.Validation;
using Credence.Application.UserContext.Validation.ValidationConsts;
using FluentValidation;

namespace Credence.Application.UserContext.UseCases.ProvisionClient;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name).ValidClientName();

        RuleFor(x => x.PermissionCodes)
            .NotEmpty().WithMessage(UserFieldValidatorConst.PermissionCodes.Required);
    }
}
