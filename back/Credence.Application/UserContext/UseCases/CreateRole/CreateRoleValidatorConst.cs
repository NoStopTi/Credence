namespace Credence.Application.UserContext.UseCases.CreateRole;

public static class CreateRoleValidatorConst
{
    public static class Name
    {
        public const string Required = "O nome do papel é obrigatório.";
        public const string MaxLength = "O nome do papel deve ter no máximo 100 caracteres.";
    }

    public static class PermissionCodes
    {
        public const string Required = "Ao menos uma permissão deve ser informada.";
    }
}
