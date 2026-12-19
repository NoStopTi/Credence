using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Infrastructure.UserContext.Data.Constants;

public static class ClientMapConst
{
    public const string TableName = "IAM_clients"; //IAM = Identity and Access Management

    public static class Constraints
    {
        public const string PrimaryKey = "PK_clients";
        public const string ClientIdIndex = "IX_clients_client_id";
    }

    public static class ColumnTypes
    {
        public const string Varchar = "VARCHAR";
    }

    public static class Columns
    {
        public const string Id = "id";
        public const string ClientId = "client_id";
        public const string SecretHash = "secret_hash";
        public const string Name = "name";
        public const string IsActive = "is_active";
        public const string CreatedAt = "created_at";
    }

    public static class Lengths
    {
        public const int ClientId = 64;
        public const int SecretHash = 256;
        /// <summary>O Domain é o dono do limite (regra 2): a coluna apenas o espelha.</summary>
        public const int Name = UserConst.ClientName.MaxLength;
    }

    public static class ClientPermissions
    {
        public const string TableName = "IAM_client_permissions";  //IAM = Identity and Access Management
        public const string ClientIdColumn = "client_row_id";
        public const string PermissionIdColumn = "permission_id";
    }
}
