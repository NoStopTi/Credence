using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkeletonApp.Infrastructure.SharedContext.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddClientsProvisionPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "IAM_permissions",
                columns: new[] { "id", "code", "description" },
                values: new object[] { new Guid("d0222f99-66fc-6769-8e49-7bd2beb44beb"), "clients.provision", "Autoprovisionar clients de agente de máquina (uso pelo instalador do Conductor.Ws)" });

            migrationBuilder.InsertData(
                table: "IAM_role_permissions",
                columns: new[] { "permission_id", "role_id" },
                values: new object[] { new Guid("d0222f99-66fc-6769-8e49-7bd2beb44beb"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("d0222f99-66fc-6769-8e49-7bd2beb44beb"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("d0222f99-66fc-6769-8e49-7bd2beb44beb"));
        }
    }
}
