namespace SkeletonApp.Api.Endpoints;

public static class ProfileEndpointConst
{
    public static class Routes
    {
        public const string Group = "/v1/me";
        public const string Profile = "";
        public const string Password = "/password";
        public const string Logout = "/logout";
    }

    public static class Tags
    {
        public const string Profile = "Profile";
    }

    public static class Messages
    {
        public const string PasswordChanged = "Senha alterada com sucesso. Faça login novamente.";
        public const string LoggedOut = "Sessão encerrada com sucesso.";
    }
}
