namespace Credence.Api.Endpoints;

public static class AdminEndpointConst
{
    public static class Routes
    {
        public const string Group = "/v1/admin/users";
        public const string List = "";
        public const string Lock = "/{id:guid}/lock";
        public const string Unlock = "/{id:guid}/unlock";
    }

    public static class Tags
    {
        public const string Admin = "Admin";
    }

    public static class Messages
    {
        public const string UserLocked = "Usuário bloqueado com sucesso.";
        public const string UserUnlocked = "Usuário desbloqueado com sucesso.";
    }
}
