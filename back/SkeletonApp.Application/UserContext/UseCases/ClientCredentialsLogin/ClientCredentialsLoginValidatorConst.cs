namespace SkeletonApp.Application.UserContext.UseCases.ClientCredentialsLogin;

public static class ClientCredentialsLoginValidatorConst
{
    public static class ClientId
    {
        public const string Required = "O client_id é obrigatório.";
    }

    public static class ClientSecret
    {
        public const string Required = "O client_secret é obrigatório.";
    }
}
