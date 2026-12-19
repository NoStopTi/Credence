using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.ClientCredentialsLogin;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty().WithMessage(ClientCredentialsLoginValidatorConst.ClientId.Required);

        RuleFor(x => x.ClientSecret)
            .NotEmpty().WithMessage(ClientCredentialsLoginValidatorConst.ClientSecret.Required);
    }
}
