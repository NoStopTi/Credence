using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SkeletonApp.Infrastructure.SharedContext.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerEmployeeAcPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "IAM_permissions",
                columns: new[] { "id", "code", "description" },
                values: new object[,]
                {
                    { new Guid("01f89aa3-b092-7582-f679-a1a40ded4415"), "transport_orders.delete", "Remover corridas de transporte" },
                    { new Guid("0d49358c-2b1a-17b4-7ce1-d354cf12b3af"), "it_assets.reveal_password", "Revelar a credencial de acesso de um ativo de TI em texto puro" },
                    { new Guid("12130d08-89c4-f759-a800-8b6d1504611a"), "hardware_suppliers.delete", "Remover fornecedores de hardware" },
                    { new Guid("1925d453-ef4c-c8fa-e337-eb1195c8757b"), "technical_requests.view", "Visualizar chamados técnicos" },
                    { new Guid("1bd1e730-256d-a570-31be-d6533207e990"), "technicians.create", "Cadastrar técnicos de TI" },
                    { new Guid("371ee9ae-556b-105c-92e0-cf26edab6e30"), "hardware_suppliers.update", "Atualizar fornecedores de hardware" },
                    { new Guid("39cfb0ea-5b1e-a9d7-1434-a6047e2b22c5"), "technicians.update", "Atualizar técnicos de TI" },
                    { new Guid("401eee65-44b2-1fde-270e-ff01183e40b2"), "sales.update", "Atualizar vendas" },
                    { new Guid("4bd5a01c-ce54-d415-3df6-4f936e91e1df"), "technical_requests.update", "Atualizar chamados técnicos" },
                    { new Guid("5933027d-7ecb-1dab-c2ae-953bbf8b4241"), "transport_orders.create", "Cadastrar corridas de transporte" },
                    { new Guid("5d861214-65cb-9080-39d2-e010909fedb4"), "it_assets.update", "Atualizar ativos de TI" },
                    { new Guid("5f57541e-76e5-8830-960d-7a9bdad2cede"), "services.view", "Visualizar atendimentos" },
                    { new Guid("6414cdbb-2f60-c961-8402-3119f9cd8d53"), "hardware_suppliers.view", "Visualizar fornecedores de hardware" },
                    { new Guid("6711a45b-d4da-6995-23b6-fad374fef1f7"), "transport_orders.view", "Visualizar corridas de transporte" },
                    { new Guid("6928e0da-069a-148c-8cab-c48cad24e363"), "technical_requests.delete", "Remover chamados técnicos" },
                    { new Guid("6e19582b-3ec2-f968-3e5e-a609feff41b8"), "technicians.delete", "Remover técnicos de TI" },
                    { new Guid("757ecb04-b897-349d-d54b-6c9956522813"), "it_assets.view", "Visualizar ativos de TI" },
                    { new Guid("76230356-ee82-35dc-e1ee-d6e0f8659dff"), "services.delete", "Remover atendimentos" },
                    { new Guid("7e9d75d7-fbae-b588-9c46-a8f6429e59a5"), "technicians.view", "Visualizar técnicos de TI" },
                    { new Guid("941a6c50-3172-9a44-e3e7-10d0a7f9beaf"), "services.update", "Atualizar atendimentos" },
                    { new Guid("9ca1b031-ae79-15e2-f840-984f1c072dc6"), "company_customers.emit_nfse", "Emitir NFS-e para clientes" },
                    { new Guid("a891af9e-06e7-fd85-1b70-3b7326446933"), "sales.view", "Visualizar vendas" },
                    { new Guid("ac14f2c6-289f-b022-5824-8e5747a1f22b"), "transport_orders.update", "Atualizar corridas de transporte" },
                    { new Guid("b4466b07-ee5d-f261-9e79-3ad010117f23"), "it_assets.create", "Cadastrar ativos de TI" },
                    { new Guid("b713a904-ef52-17cc-6534-f7cf92e00146"), "it_assets.delete", "Remover ativos de TI" },
                    { new Guid("c96e3056-72f4-85d4-4a6b-0e7a2659f736"), "sales.create", "Cadastrar vendas" },
                    { new Guid("d162f768-3ee6-660c-4a40-fe5206028891"), "technical_requests.create", "Abrir chamados técnicos" },
                    { new Guid("d6a5948d-982f-34dc-f117-8e60f8daed0e"), "services.create", "Cadastrar atendimentos" },
                    { new Guid("df86d0fd-5826-c24f-60e2-9d3c6ee4b28c"), "hardware_suppliers.create", "Cadastrar fornecedores de hardware" },
                    { new Guid("e98e177a-cd1b-1b13-49c1-2a500c4e65e2"), "financial_reports.view", "Visualizar relatórios financeiros" },
                    { new Guid("f450b63d-a92c-9508-9391-e341b60803b3"), "sales.delete", "Remover vendas" }
                });

            migrationBuilder.InsertData(
                table: "IAM_role_permissions",
                columns: new[] { "permission_id", "role_id" },
                values: new object[,]
                {
                    { new Guid("01f89aa3-b092-7582-f679-a1a40ded4415"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("0d49358c-2b1a-17b4-7ce1-d354cf12b3af"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("12130d08-89c4-f759-a800-8b6d1504611a"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("1925d453-ef4c-c8fa-e337-eb1195c8757b"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("1bd1e730-256d-a570-31be-d6533207e990"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("371ee9ae-556b-105c-92e0-cf26edab6e30"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("39cfb0ea-5b1e-a9d7-1434-a6047e2b22c5"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("401eee65-44b2-1fde-270e-ff01183e40b2"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("4bd5a01c-ce54-d415-3df6-4f936e91e1df"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("5933027d-7ecb-1dab-c2ae-953bbf8b4241"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("5d861214-65cb-9080-39d2-e010909fedb4"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("5f57541e-76e5-8830-960d-7a9bdad2cede"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("6414cdbb-2f60-c961-8402-3119f9cd8d53"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("6711a45b-d4da-6995-23b6-fad374fef1f7"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("6928e0da-069a-148c-8cab-c48cad24e363"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("6e19582b-3ec2-f968-3e5e-a609feff41b8"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("757ecb04-b897-349d-d54b-6c9956522813"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("76230356-ee82-35dc-e1ee-d6e0f8659dff"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("7e9d75d7-fbae-b588-9c46-a8f6429e59a5"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("941a6c50-3172-9a44-e3e7-10d0a7f9beaf"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("9ca1b031-ae79-15e2-f840-984f1c072dc6"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("a891af9e-06e7-fd85-1b70-3b7326446933"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("ac14f2c6-289f-b022-5824-8e5747a1f22b"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("b4466b07-ee5d-f261-9e79-3ad010117f23"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("b713a904-ef52-17cc-6534-f7cf92e00146"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("c96e3056-72f4-85d4-4a6b-0e7a2659f736"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("d162f768-3ee6-660c-4a40-fe5206028891"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("d6a5948d-982f-34dc-f117-8e60f8daed0e"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("df86d0fd-5826-c24f-60e2-9d3c6ee4b28c"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("e98e177a-cd1b-1b13-49c1-2a500c4e65e2"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") },
                    { new Guid("f450b63d-a92c-9508-9391-e341b60803b3"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("01f89aa3-b092-7582-f679-a1a40ded4415"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("0d49358c-2b1a-17b4-7ce1-d354cf12b3af"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("12130d08-89c4-f759-a800-8b6d1504611a"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("1925d453-ef4c-c8fa-e337-eb1195c8757b"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("1bd1e730-256d-a570-31be-d6533207e990"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("371ee9ae-556b-105c-92e0-cf26edab6e30"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("39cfb0ea-5b1e-a9d7-1434-a6047e2b22c5"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("401eee65-44b2-1fde-270e-ff01183e40b2"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("4bd5a01c-ce54-d415-3df6-4f936e91e1df"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("5933027d-7ecb-1dab-c2ae-953bbf8b4241"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("5d861214-65cb-9080-39d2-e010909fedb4"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("5f57541e-76e5-8830-960d-7a9bdad2cede"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("6414cdbb-2f60-c961-8402-3119f9cd8d53"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("6711a45b-d4da-6995-23b6-fad374fef1f7"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("6928e0da-069a-148c-8cab-c48cad24e363"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("6e19582b-3ec2-f968-3e5e-a609feff41b8"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("757ecb04-b897-349d-d54b-6c9956522813"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("76230356-ee82-35dc-e1ee-d6e0f8659dff"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("7e9d75d7-fbae-b588-9c46-a8f6429e59a5"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("941a6c50-3172-9a44-e3e7-10d0a7f9beaf"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("9ca1b031-ae79-15e2-f840-984f1c072dc6"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("a891af9e-06e7-fd85-1b70-3b7326446933"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("ac14f2c6-289f-b022-5824-8e5747a1f22b"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("b4466b07-ee5d-f261-9e79-3ad010117f23"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("b713a904-ef52-17cc-6534-f7cf92e00146"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("c96e3056-72f4-85d4-4a6b-0e7a2659f736"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("d162f768-3ee6-660c-4a40-fe5206028891"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("d6a5948d-982f-34dc-f117-8e60f8daed0e"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("df86d0fd-5826-c24f-60e2-9d3c6ee4b28c"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("e98e177a-cd1b-1b13-49c1-2a500c4e65e2"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { new Guid("f450b63d-a92c-9508-9391-e341b60803b3"), new Guid("2e1c6ffc-72cc-44a2-9c11-9f74c355bd46") });

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("01f89aa3-b092-7582-f679-a1a40ded4415"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("0d49358c-2b1a-17b4-7ce1-d354cf12b3af"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("12130d08-89c4-f759-a800-8b6d1504611a"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("1925d453-ef4c-c8fa-e337-eb1195c8757b"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("1bd1e730-256d-a570-31be-d6533207e990"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("371ee9ae-556b-105c-92e0-cf26edab6e30"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("39cfb0ea-5b1e-a9d7-1434-a6047e2b22c5"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("401eee65-44b2-1fde-270e-ff01183e40b2"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("4bd5a01c-ce54-d415-3df6-4f936e91e1df"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("5933027d-7ecb-1dab-c2ae-953bbf8b4241"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("5d861214-65cb-9080-39d2-e010909fedb4"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("5f57541e-76e5-8830-960d-7a9bdad2cede"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("6414cdbb-2f60-c961-8402-3119f9cd8d53"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("6711a45b-d4da-6995-23b6-fad374fef1f7"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("6928e0da-069a-148c-8cab-c48cad24e363"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("6e19582b-3ec2-f968-3e5e-a609feff41b8"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("757ecb04-b897-349d-d54b-6c9956522813"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("76230356-ee82-35dc-e1ee-d6e0f8659dff"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("7e9d75d7-fbae-b588-9c46-a8f6429e59a5"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("941a6c50-3172-9a44-e3e7-10d0a7f9beaf"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("9ca1b031-ae79-15e2-f840-984f1c072dc6"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("a891af9e-06e7-fd85-1b70-3b7326446933"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("ac14f2c6-289f-b022-5824-8e5747a1f22b"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("b4466b07-ee5d-f261-9e79-3ad010117f23"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("b713a904-ef52-17cc-6534-f7cf92e00146"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("c96e3056-72f4-85d4-4a6b-0e7a2659f736"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("d162f768-3ee6-660c-4a40-fe5206028891"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("d6a5948d-982f-34dc-f117-8e60f8daed0e"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("df86d0fd-5826-c24f-60e2-9d3c6ee4b28c"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("e98e177a-cd1b-1b13-49c1-2a500c4e65e2"));

            migrationBuilder.DeleteData(
                table: "IAM_permissions",
                keyColumn: "id",
                keyValue: new Guid("f450b63d-a92c-9508-9391-e341b60803b3"));
        }
    }
}
