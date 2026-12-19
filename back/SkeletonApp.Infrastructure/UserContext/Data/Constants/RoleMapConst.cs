using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Infrastructure.UserContext.Data.Constants;

public static class RoleMapConst
{
    public const string TableName = "IAM_roles"; //IAM = Identity and Access Management

    public static class Constraints
    {
        public const string PrimaryKey = "PK_roles";
        public const string NameIndex = "IX_roles_name";
    }

    public static class ColumnTypes
    {
        public const string Varchar = "VARCHAR";
    }

    public static class Columns
    {
        public const string Id = "id";
        public const string Name = "name";
    }

    public static class Lengths
    {
        /// <summary>O Domain é o dono do limite (regra 2): a coluna apenas o espelha.</summary>
        public const int Name = UserConst.RoleName.MaxLength;
    }

    public static class UserRoles
    {
        public const string TableName = "IAM_user_roles"; //IAM = Identity and Access Management
        public const string UserIdColumn = "user_id";
        public const string RoleIdColumn = "role_id";
    }
}
