using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Credence.Infrastructure.back.Credence.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "clients",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    client_id = table.Column<string>(type: "VARCHAR(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    secret_hash = table.Column<string>(type: "VARCHAR(256)", maxLength: 256, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    name = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    is_active = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clients", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "permissions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    code = table.Column<string>(type: "VARCHAR(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description = table.Column<string>(type: "VARCHAR(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permissions", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    name = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    name = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "VARCHAR(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    password_hash = table.Column<string>(type: "VARCHAR(256)", maxLength: 256, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<int>(type: "int", nullable: false),
                    failed_login_attempts = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    locked_until = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    is_manually_locked = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    lock_reason = table.Column<string>(type: "VARCHAR(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    two_factor_enabled = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    two_factor_secret = table.Column<string>(type: "VARCHAR(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    two_factor_temporary_token = table.Column<string>(type: "VARCHAR(128)", maxLength: 128, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    two_factor_temporary_token_expires_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    refresh_token = table.Column<string>(type: "VARCHAR(128)", maxLength: 128, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    refresh_token_expires_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    is_email_confirmed = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    email_confirmation_token = table.Column<string>(type: "VARCHAR(128)", maxLength: 128, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email_confirmation_token_expires_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    password_reset_token = table.Column<string>(type: "VARCHAR(128)", maxLength: 128, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    password_reset_token_expires_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    password_expires_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    last_login_at = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "client_permissions",
                columns: table => new
                {
                    client_row_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    permission_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_permissions", x => new { x.client_row_id, x.permission_id });
                    table.ForeignKey(
                        name: "FK_client_permissions_clients_client_row_id",
                        column: x => x.client_row_id,
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_client_permissions_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "role_permissions",
                columns: table => new
                {
                    role_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    permission_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_role_permissions", x => new { x.role_id, x.permission_id });
                    table.ForeignKey(
                        name: "FK_role_permissions_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_role_permissions_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    role_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_roles", x => new { x.user_id, x.role_id });
                    table.ForeignKey(
                        name: "FK_user_roles_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_roles_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "id", "code", "description" },
                values: new object[,]
                {
                    { new Guid("2307050c-4f67-c25b-6eab-6184c11b5f79"), "emails.send", "Enviar e-mails" },
                    { new Guid("2cbc48b9-2424-27a2-31c7-923808075a27"), "machines.heartbeat", "Enviar heartbeat e consultar regras de negócio (uso por agente de máquina)" },
                    { new Guid("31372376-46ed-433c-a2d4-1b5b493c2b4b"), "machines.create", "Cadastrar máquinas" },
                    { new Guid("3dc9f0ad-cbab-a422-1390-e2dc6c5e0429"), "company_customers.create", "Cadastrar clientes" },
                    { new Guid("3f48952a-c012-0bce-fef6-210e8a183fb9"), "aggregate_apps.manage", "Gerenciar aplicativos agregados" },
                    { new Guid("40398ee9-8189-e03d-434c-c0de0efcdb33"), "uploads.manage", "Gerenciar uploads de arquivos" },
                    { new Guid("48705c50-ad70-3241-2bad-515a8cf19e70"), "machines.view", "Visualizar máquinas" },
                    { new Guid("501ababb-3688-7a93-2e94-b99bd70116a3"), "employees.update", "Atualizar funcionários" },
                    { new Guid("5503a71e-6d4e-3b58-b07b-ec6c50f5ce8e"), "company_customers.view", "Visualizar clientes" },
                    { new Guid("5eb1a5ce-fcf3-bedb-4b14-40e2a2876470"), "employees.manage_folder_access", "Gerenciar permissões de pasta de funcionários" },
                    { new Guid("6bf642d5-c001-6c25-9eff-9fa4e90dbbb5"), "machines.delete", "Remover máquinas" },
                    { new Guid("8f8a4991-88e8-a734-9ad3-2a67fc04c401"), "aggregate_apps.read", "Consultar aplicativos agregados (uso por agente de máquina)" },
                    { new Guid("bb6c972a-c157-a055-7a4d-b4f4a0663633"), "employees.create", "Cadastrar funcionários" },
                    { new Guid("cdca08a7-7c1a-e0d0-4788-e8bd556e2254"), "machines.report", "Enviar relatório de hardware (uso por agente de máquina)" },
                    { new Guid("dd438917-22ca-9cd3-7629-d53a72fbf635"), "employees.terminate", "Desligar funcionários" },
                    { new Guid("de043e38-fb24-b24f-d8af-00cefe86444d"), "employees.check_status", "Consultar o próprio status de desligamento (uso por agente de máquina)" },
                    { new Guid("ea2a5b1a-3bad-7dc0-4bda-e9d8f6861f18"), "employees.view", "Visualizar funcionários" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_client_permissions_permission_id",
                table: "client_permissions",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "IX_clients_client_id",
                table: "clients",
                column: "client_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_permissions_code",
                table: "permissions",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_role_permissions_permission_id",
                table: "role_permissions",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "IX_roles_name",
                table: "roles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_roles_role_id",
                table: "user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "client_permissions");

            migrationBuilder.DropTable(
                name: "role_permissions");

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropTable(
                name: "clients");

            migrationBuilder.DropTable(
                name: "permissions");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
