using Credence.Domain.UserContext.Constants;
using FluentValidation;

namespace Credence.Application.UserContext.UseCases.LockUser;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage(LockUserValidatorConst.ReasonRequired)
            .MaximumLength(UserConst.LockReason.MaxLength).WithMessage(LockUserValidatorConst.ReasonMaxLength);
    }
}
