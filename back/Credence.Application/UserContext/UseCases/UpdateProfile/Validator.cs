using Credence.Application.UserContext.Validation;
using FluentValidation;

namespace Credence.Application.UserContext.UseCases.UpdateProfile;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator() => RuleFor(x => x.Name).ValidUserName();
}
