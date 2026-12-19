using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkeletonApp.Infrastructure.SharedContext.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "IAM_clients",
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
                name: "IAM_permissions",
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
                name: "IAM_roles",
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
                name: "IAM_users",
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
                    two_factor_secret = table.Column<string>(type: "VARCHAR(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    two_factor_temporary_token = table.Column<string>(type: "VARCHAR(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    two_factor_temporary_token_expires_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    refresh_token = table.Column<string>(type: "VARCHAR(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    refresh_token_expires_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    is_email_confirmed = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    email_confirmation_token = table.Column<string>(type: "VARCHAR(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email_confirmation_token_expires_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    password_reset_token = table.Column<string>(type: "VARCHAR(64)", maxLength: 64, nullable: true)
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
                name: "IAM_client_permissions",
                columns: table => new
                {
                    client_row_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    permission_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IAM_client_permissions", x => new { x.client_row_id, x.permission_id });
                    table.ForeignKey(
                        name: "FK_IAM_client_permissions_IAM_clients_client_row_id",
                        column: x => x.client_row_id,
                        principalTable: "IAM_clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IAM_client_permissions_IAM_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "IAM_permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "IAM_role_permissions",
                columns: table => new
                {
                    role_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    permission_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IAM_role_permissions", x => new { x.role_id, x.permission_id });
                    table.ForeignKey(
                        name: "FK_IAM_role_permissions_IAM_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "IAM_permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IAM_role_permissions_IAM_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "IAM_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "IAM_user_roles",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    role_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IAM_user_roles", x => new { x.user_id, x.role_id });
                    table.ForeignKey(
                        name: "FK_IAM_user_roles_IAM_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "IAM_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IAM_user_roles_IAM_users_user_id",
                        column: x => x.user_id,
                        principalTable: "IAM_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "IAM_permissions",
                columns: new[] { "id", "code", "description" },
                values: new object[] { new Guid("db0f9fae-09f8-6465-78ce-f7e6775b1030"), "identity.admin", "Administrar usuários, papéis e clients" });

            migrationBuilder.InsertData(
                table: "IAM_roles",
                columns: new[] { "id", "name" },
                values: new object[] { new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46"), "Administrator" });

            migrationBuilder.InsertData(
                table: "IAM_role_permissions",
                columns: new[] { "permission_id", "role_id" },
                values: new object[] { new Guid("db0f9fae-09f8-6465-78ce-f7e6775b1030"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.CreateIndex(
                name: "IX_IAM_client_permissions_permission_id",
                table: "IAM_client_permissions",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "IX_clients_client_id",
                table: "IAM_clients",
                column: "client_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_permissions_code",
                table: "IAM_permissions",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IAM_role_permissions_permission_id",
                table: "IAM_role_permissions",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "IX_roles_name",
                table: "IAM_roles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IAM_user_roles_role_id",
                table: "IAM_user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "IAM_users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IAM_client_permissions");

            migrationBuilder.DropTable(
                name: "IAM_role_permissions");

            migrationBuilder.DropTable(
                name: "IAM_user_roles");

            migrationBuilder.DropTable(
                name: "IAM_clients");

            migrationBuilder.DropTable(
                name: "IAM_permissions");

            migrationBuilder.DropTable(
                name: "IAM_roles");

            migrationBuilder.DropTable(
                name: "IAM_users");
        }
    }
}
