using System;
using Microsoft.EntityFrameworkCore.Migrations;
using SkeletonApp.Infrastructure.SharedContext.Data;

#nullable disable

namespace SkeletonApp.Infrastructure.SharedContext.Data.Migrations;

/// <inheritdoc />
public partial class _20261219185326_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(PostgresTextSearch.InstallSql);

        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:CollationDefinition:ignore_case_and_accents", "und-u-ks-level1,und-u-ks-level1,icu,False")
            .Annotation("Npgsql:CollationSchemasResolved", true);

        migrationBuilder.CreateTable(
            name: "iam_clients",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                client_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false, collation: "ignore_case_and_accents"),
                secret_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false, collation: "C"),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, collation: "ignore_case_and_accents"),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_clients", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "iam_permissions",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false, collation: "ignore_case_and_accents"),
                description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, collation: "ignore_case_and_accents")
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_permissions", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "iam_roles",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, collation: "ignore_case_and_accents")
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_roles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "iam_users",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, collation: "ignore_case_and_accents"),
                email = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false, collation: "ignore_case_and_accents"),
                password_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false, collation: "C"),
                status = table.Column<int>(type: "integer", nullable: false),
                failed_login_attempts = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                locked_until = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                is_manually_locked = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                lock_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, collation: "ignore_case_and_accents"),
                two_factor_enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                two_factor_secret = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true, collation: "C"),
                two_factor_temporary_token = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true, collation: "C"),
                two_factor_temporary_token_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                refresh_token = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true, collation: "C"),
                refresh_token_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                is_email_confirmed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                email_confirmation_token = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true, collation: "C"),
                email_confirmation_token_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                password_reset_token = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true, collation: "C"),
                password_reset_token_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                password_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                last_login_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "iam_client_permissions",
            columns: table => new
            {
                client_row_id = table.Column<Guid>(type: "uuid", nullable: false),
                permission_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_iam_client_permissions", x => new { x.client_row_id, x.permission_id });
                table.ForeignKey(
                    name: "fk_iam_client_permissions_iam_clients_client_row_id",
                    column: x => x.client_row_id,
                    principalTable: "iam_clients",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_iam_client_permissions_iam_permissions_permission_id",
                    column: x => x.permission_id,
                    principalTable: "iam_permissions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "iam_role_permissions",
            columns: table => new
            {
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                permission_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_iam_role_permissions", x => new { x.role_id, x.permission_id });
                table.ForeignKey(
                    name: "fk_iam_role_permissions_iam_permissions_permission_id",
                    column: x => x.permission_id,
                    principalTable: "iam_permissions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_iam_role_permissions_iam_roles_role_id",
                    column: x => x.role_id,
                    principalTable: "iam_roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "iam_user_roles",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                role_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_iam_user_roles", x => new { x.user_id, x.role_id });
                table.ForeignKey(
                    name: "fk_iam_user_roles_iam_roles_role_id",
                    column: x => x.role_id,
                    principalTable: "iam_roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_iam_user_roles_iam_users_user_id",
                    column: x => x.user_id,
                    principalTable: "iam_users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "iam_permissions",
            columns: new[] { "id", "code", "description" },
            values: new object[] { new Guid("db0f9fae-09f8-6465-78ce-f7e6775b1030"), "identity.admin", "Administrar usuários, papéis e clients" });

        migrationBuilder.InsertData(
            table: "iam_roles",
            columns: new[] { "id", "name" },
            values: new object[] { new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46"), "Administrator" });

        migrationBuilder.InsertData(
            table: "iam_role_permissions",
            columns: new[] { "permission_id", "role_id" },
            values: new object[] { new Guid("db0f9fae-09f8-6465-78ce-f7e6775b1030"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

        migrationBuilder.CreateIndex(
            name: "ix_iam_client_permissions_permission_id",
            table: "iam_client_permissions",
            column: "permission_id");

        migrationBuilder.CreateIndex(
            name: "ix_clients_client_id",
            table: "iam_clients",
            column: "client_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_permissions_code",
            table: "iam_permissions",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_iam_role_permissions_permission_id",
            table: "iam_role_permissions",
            column: "permission_id");

        migrationBuilder.CreateIndex(
            name: "ix_roles_name",
            table: "iam_roles",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_iam_user_roles_role_id",
            table: "iam_user_roles",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_users_email",
            table: "iam_users",
            column: "email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "iam_client_permissions");

        migrationBuilder.DropTable(
            name: "iam_role_permissions");

        migrationBuilder.DropTable(
            name: "iam_user_roles");

        migrationBuilder.DropTable(
            name: "iam_clients");

        migrationBuilder.DropTable(
            name: "iam_permissions");

        migrationBuilder.DropTable(
            name: "iam_roles");

        migrationBuilder.DropTable(
            name: "iam_users");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:CollationDefinition:ignore_case_and_accents", "und-u-ks-level1,und-u-ks-level1,icu,False")
            .OldAnnotation("Npgsql:CollationSchemasResolved", true);

        migrationBuilder.Sql(PostgresTextSearch.UninstallSql);
    }
}
