using Credence.Domain.UserContext.Constants;

namespace Credence.Application.UserContext.UseCases.ResetPassword;

public static class ResetPasswordValidatorConst
{
    public const string TokenRequired = "O token é obrigatório.";

    public static class Password
    {
        public const string Required = "A nova senha é obrigatória.";
        public static readonly string MinLength = $"A senha deve ter pelo menos {UserConst.Password.MinLength} caracteres.";
        public static readonly string MaxLength = $"A senha deve ter no máximo {UserConst.Password.MaxLength} caracteres.";
        public const string RequiresUppercase = "A senha deve conter pelo menos uma letra maiúscula.";
        public const string RequiresLowercase = "A senha deve conter pelo menos uma letra minúscula.";
        public const string RequiresDigit = "A senha deve conter pelo menos um número.";
        public const string RequiresSpecialChar = "A senha deve conter pelo menos um caractere especial.";
    }
}
