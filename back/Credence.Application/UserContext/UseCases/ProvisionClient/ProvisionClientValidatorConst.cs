namespace Credence.Application.UserContext.UseCases.ProvisionClient;

public static class ProvisionClientValidatorConst
{
    public static class Name
    {
        public const string Required = "O nome do client é obrigatório.";
        public const string MaxLength = "O nome do client deve ter no máximo 100 caracteres.";
    }

    public static class PermissionCodes
    {
        public const string Required = "Ao menos uma permissão deve ser informada.";
    }
}
