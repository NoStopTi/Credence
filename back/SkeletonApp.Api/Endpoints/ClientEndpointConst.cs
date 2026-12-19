namespace SkeletonApp.Api.Endpoints;

public static class ClientEndpointConst
{
    public static class Routes
    {
        public const string Group = "/v1/admin/clients";
        public const string Item = "/{id:guid}";
        public const string Revoke = "/{id:guid}/revoke";
        public const string Reactivate = "/{id:guid}/reactivate";
        public const string RotateSecret = "/{id:guid}/secret/rotate";
    }

    public static class Tags
    {
        public const string Clients = "Clients";
    }

    public static class Messages
    {
        public const string ClientRevoked = "Client revogado com sucesso.";
        public const string ClientReactivated = "Client reativado com sucesso.";
        public const string ClientDeleted = "Client removido com sucesso.";
    }
}
