namespace SkeletonApp.Infrastructure.UserContext.Data.Constants;

public static class PermissionMapConst
{
    public const string TableName = "iam_permissions"; //IAM = Identity and Access Management

    public static class Constraints
    {
        public const string PrimaryKey = "pk_permissions";
        public const string CodeIndex = "ix_permissions_code";
    }

    public static class Columns
    {
        public const string Id = "id";
        public const string Code = "code";
        public const string Description = "description";
    }

    public static class Lengths
    {
        public const int Code = 150;
        public const int Description = 200;
    }

    public static class RolePermissions
    {
        public const string TableName = "iam_role_permissions";  //IAM = Identity and Access Management
        public const string RoleIdColumn = "role_id";
        public const string PermissionIdColumn = "permission_id";
    }
}
