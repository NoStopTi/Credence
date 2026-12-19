using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Application.UserContext.Validation.ValidationConsts;

/// <summary>
/// Mensagens de validação dos campos de usuário compartilhados por todos os use cases que os
/// recebem (cadastro público, criação por administrador, edição, troca e redefinição de senha).
/// Fonte única: cada limite vem de <see cref="UserConst"/>, e cada mensagem existe uma só vez.
/// </summary>
public static class UserFieldValidatorConst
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

    public static class RoleName
    {
        public const string Required = "O nome do papel é obrigatório.";
        public static readonly string MinLength = $"O nome do papel deve ter pelo menos {UserConst.RoleName.MinLength} caracteres.";
        public static readonly string MaxLength = $"O nome do papel deve ter no máximo {UserConst.RoleName.MaxLength} caracteres.";
    }

    public static class ClientName
    {
        public const string Required = "O nome do client é obrigatório.";
        public static readonly string MinLength = $"O nome do client deve ter pelo menos {UserConst.ClientName.MinLength} caracteres.";
        public static readonly string MaxLength = $"O nome do client deve ter no máximo {UserConst.ClientName.MaxLength} caracteres.";
    }

    public static class PermissionCodes
    {
        public const string Required = "Ao menos uma permissão deve ser informada.";
    }

    public static class RoleIds
    {
        public const string NotNull = "A lista de papéis é obrigatória (envie uma lista vazia para remover todos).";
    }
}
