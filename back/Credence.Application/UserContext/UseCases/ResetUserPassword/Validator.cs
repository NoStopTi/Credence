using Credence.Application.UserContext.Validation;
using FluentValidation;

namespace Credence.Application.UserContext.UseCases.ResetUserPassword;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator() =>
        When(x => !string.IsNullOrWhiteSpace(x.NewPassword), () =>
            RuleFor(x => x.NewPassword!).ValidPassword());
}
