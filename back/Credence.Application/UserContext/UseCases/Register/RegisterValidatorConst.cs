using Credence.Domain.UserContext.Constants;

namespace Credence.Application.UserContext.UseCases.Register;

public static class RegisterValidatorConst
{
    public static class Name
    {
        public const string Required = "O nome é obrigatório.";
        public static readonly string MinLength = $"O nome deve ter pelo menos {UserConst.Name.MinLength} caracteres.";
        public static readonly string MaxLength = $"O nome deve ter no máximo {UserConst.Name.MaxLength} caracteres.";
    }

    public static class Email
    {
        public const string Required = "O e-mail é obrigatório.";
        public static readonly string MaxLength = $"O e-mail deve ter no máximo {UserConst.Email.MaxLength} caracteres.";
        public const string Invalid = "Formato de e-mail inválido.";
    }

    public static class Password
    {
        public const string Required = "A senha é obrigatória.";
        public static readonly string MinLength = $"A senha deve ter pelo menos {UserConst.Password.MinLength} caracteres.";
        public static readonly string MaxLength = $"A senha deve ter no máximo {UserConst.Password.MaxLength} caracteres.";
        public const string RequiresUppercase = "A senha deve conter pelo menos uma letra maiúscula.";
        public const string RequiresLowercase = "A senha deve conter pelo menos uma letra minúscula.";
        public const string RequiresDigit = "A senha deve conter pelo menos um número.";
        public const string RequiresSpecialChar = "A senha deve conter pelo menos um caractere especial.";
    }
}
