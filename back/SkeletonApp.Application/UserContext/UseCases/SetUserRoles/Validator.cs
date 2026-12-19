using FluentValidation;

namespace SkeletonApp.Application.UserContext.UseCases.SetUserRoles;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator() =>
        RuleFor(x => x.RoleIds).NotNull().WithMessage(SetUserRolesValidatorConst.RoleIdsRequired);
}
