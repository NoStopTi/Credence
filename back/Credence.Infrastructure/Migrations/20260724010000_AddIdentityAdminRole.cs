using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Credence.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityAdminRole : Migration
    {
        private static readonly Guid AdministratorRoleId = new("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46");
        private static readonly Guid IdentityAdminPermissionId = new("db0f9fae-09f8-6465-78ce-f7e6775b1030");

        private static readonly Guid[] AllPermissionIds =
        [
            new("ea2a5b1a-3bad-7dc0-4bda-e9d8f6861f18"), // employees.view
            new("bb6c972a-c157-a055-7a4d-b4f4a0663633"), // employees.create
            new("501ababb-3688-7a93-2e94-b99bd70116a3"), // employees.update
            new("dd438917-22ca-9cd3-7629-d53a72fbf635"), // employees.terminate
            new("5eb1a5ce-fcf3-bedb-4b14-40e2a2876470"), // employees.manage_folder_access
            new("de043e38-fb24-b24f-d8af-00cefe86444d"), // employees.check_status
            new("48705c50-ad70-3241-2bad-515a8cf19e70"), // machines.view
            new("31372376-46ed-433c-a2d4-1b5b493c2b4b"), // machines.create
            new("6bf642d5-c001-6c25-9eff-9fa4e90dbbb5"), // machines.delete
            new("2cbc48b9-2424-27a2-31c7-923808075a27"), // machines.heartbeat
            new("cdca08a7-7c1a-e0d0-4788-e8bd556e2254"), // machines.report
            new("5503a71e-6d4e-3b58-b07b-ec6c50f5ce8e"), // company_customers.view
            new("3dc9f0ad-cbab-a422-1390-e2dc6c5e0429"), // company_customers.create
            new("40398ee9-8189-e03d-434c-c0de0efcdb33"), // uploads.manage
            new("2307050c-4f67-c25b-6eab-6184c11b5f79"), // emails.send
            new("3f48952a-c012-0bce-fef6-210e8a183fb9"), // aggregate_apps.manage
            new("8f8a4991-88e8-a734-9ad3-2a67fc04c401"), // aggregate_apps.read
            IdentityAdminPermissionId,
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "permissions",
                columns: ["id", "code", "description"],
                values: new object[] { IdentityAdminPermissionId, "identity.admin", "Administrar usuários, papéis e clients (superusuário do Credence)" });

            migrationBuilder.InsertData(
                table: "roles",
                columns: ["id", "name"],
                values: new object[] { AdministratorRoleId, "Administrator" });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: ["role_id", "permission_id"],
                values: BuildRolePermissionRows());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: ["role_id", "permission_id"],
                keyValues: BuildRolePermissionRows());

            migrationBuilder.DeleteData(
                table: "roles",
                keyColumn: "id",
                keyValue: AdministratorRoleId);

            migrationBuilder.DeleteData(
                table: "permissions",
                keyColumn: "id",
                keyValue: IdentityAdminPermissionId);
        }

        private static object[,] BuildRolePermissionRows()
        {
            var rows = new object[AllPermissionIds.Length, 2];
            for (var i = 0; i < AllPermissionIds.Length; i++)
            {
                rows[i, 0] = AdministratorRoleId;
                rows[i, 1] = AllPermissionIds[i];
            }
            return rows;
        }
    }
}
