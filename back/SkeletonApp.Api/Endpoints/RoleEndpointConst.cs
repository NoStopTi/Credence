namespace SkeletonApp.Api.Endpoints;

public static class RoleEndpointConst
{
    public static class Routes
    {
        public const string Group = "/v1/admin/roles";
        public const string Item = "/{id:guid}";
        public const string RoleLocation = "/v1/admin/roles/";
        public const string UserRolesGroup = "/v1/admin/users/{userId:guid}/roles";
        public const string UserRoleItem = "/{roleId:guid}";
    }

    public static class Tags
    {
        public const string Roles = "Roles";
    }

    public static class Messages
    {
        public const string RoleAssigned = "Papel atribuído ao usuário com sucesso.";
        public const string RoleRemoved = "Papel removido do usuário com sucesso.";
        public const string RoleDeleted = "Papel removido com sucesso.";
    }
}
