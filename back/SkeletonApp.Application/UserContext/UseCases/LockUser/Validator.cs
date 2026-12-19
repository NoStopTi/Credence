using SkeletonApp.Domain.UserContext.Constants;
using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.LockUser;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage(LockUserValidatorConst.ReasonRequired)
            .MaximumLength(UserConst.LockReason.MaxLength).WithMessage(LockUserValidatorConst.ReasonMaxLength);
    }
}
