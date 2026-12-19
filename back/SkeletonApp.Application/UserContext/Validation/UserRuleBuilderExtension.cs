using SkeletonApp.Application.UserContext.Validation.ValidationConsts;
using SkeletonApp.Domain.UserContext.Constants;
using FluentValidation;

namespace SkeletonApp.Application.UserContext.Validation;

/// <summary>
/// Regras reutilizáveis dos campos de usuário. Sem elas, cada validador repetiria a mesma
/// cadeia de sete regras de senha — e um ajuste na política de senha teria de ser replicado
/// em todos os use cases que a recebem.
/// </summary>
public static class UserRuleBuilderExtension
{
    public static IRuleBuilderOptions<T, string> ValidUserName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage(UserFieldValidatorConst.Name.Required)
            .MinimumLength(UserConst.Name.MinLength).WithMessage(UserFieldValidatorConst.Name.MinLength)
            .MaximumLength(UserConst.Name.MaxLength).WithMessage(UserFieldValidatorConst.Name.MaxLength);

    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage(UserFieldValidatorConst.Email.Required)
            .MaximumLength(UserConst.Email.MaxLength).WithMessage(UserFieldValidatorConst.Email.MaxLength)
            .Matches(UserConst.Email.Pattern).WithMessage(UserFieldValidatorConst.Email.Invalid);

    public static IRuleBuilderOptions<T, string> ValidPassword<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage(UserFieldValidatorConst.Password.Required)
            .MinimumLength(UserConst.Password.MinLength).WithMessage(UserFieldValidatorConst.Password.MinLength)
            .MaximumLength(UserConst.Password.MaxLength).WithMessage(UserFieldValidatorConst.Password.MaxLength)
            .Matches(UserConst.Password.UppercasePattern).WithMessage(UserFieldValidatorConst.Password.RequiresUppercase)
            .Matches(UserConst.Password.LowercasePattern).WithMessage(UserFieldValidatorConst.Password.RequiresLowercase)
            .Matches(UserConst.Password.DigitPattern).WithMessage(UserFieldValidatorConst.Password.RequiresDigit)
            .Matches(UserConst.Password.SpecialCharPattern).WithMessage(UserFieldValidatorConst.Password.RequiresSpecialChar);

    public static IRuleBuilderOptions<T, string> ValidRoleName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage(UserFieldValidatorConst.RoleName.Required)
            .MinimumLength(UserConst.RoleName.MinLength).WithMessage(UserFieldValidatorConst.RoleName.MinLength)
            .MaximumLength(UserConst.RoleName.MaxLength).WithMessage(UserFieldValidatorConst.RoleName.MaxLength);

    public static IRuleBuilderOptions<T, string> ValidClientName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage(UserFieldValidatorConst.ClientName.Required)
            .MinimumLength(UserConst.ClientName.MinLength).WithMessage(UserFieldValidatorConst.ClientName.MinLength)
            .MaximumLength(UserConst.ClientName.MaxLength).WithMessage(UserFieldValidatorConst.ClientName.MaxLength);
}
