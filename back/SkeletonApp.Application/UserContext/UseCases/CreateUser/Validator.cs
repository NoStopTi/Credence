using SkeletonApp.Application.UserContext.Validation;
using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.CreateUser;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name).ValidUserName();
        RuleFor(x => x.Email).ValidEmail();

        // Senha em branco é um pedido explícito de senha gerada pelo sistema — só validamos
        // a complexidade quando o administrador realmente digitou uma.
        When(x => !string.IsNullOrWhiteSpace(x.Password), () =>
            RuleFor(x => x.Password!).ValidPassword());
    }
}
