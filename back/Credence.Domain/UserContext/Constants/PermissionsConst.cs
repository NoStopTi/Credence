namespace Credence.Domain.UserContext.Constants;

/// <summary>
/// Códigos de permissão emitidos como claim "permission" no JWT.
/// Este é o contrato entre a Credence.Api (emissor) e qualquer API consumidora
/// (ex.: CustomerEmployeeAC.Api) que valide o token — os códigos devem
/// permanecer sincronizados manualmente até existir um pacote de contratos compartilhado.
/// </summary>
public static class PermissionsConst
{
    /// <summary>
    /// Separador entre o grupo e a ação dentro de um código de permissão ("employees.view").
    /// A listagem de permissões usa esta constante para derivar o grupo exibido na UI.
    /// </summary>
    public const char CodeGroupSeparator = '.';

    public static class Employees
    {
        public const string View = "employees.view";
        public const string Create = "employees.create";
        public const string Update = "employees.update";
        public const string Terminate = "employees.terminate";
        public const string ManageFolderAccess = "employees.manage_folder_access";
        public const string CheckStatus = "employees.check_status";
    }

    public static class Machines
    {
        public const string View = "machines.view";
        public const string Create = "machines.create";
        public const string Delete = "machines.delete";
        public const string Heartbeat = "machines.heartbeat";
        public const string Report = "machines.report";
    }

    public static class CompanyCustomers
    {
        public const string View = "company_customers.view";
        public const string Create = "company_customers.create";
        public const string EmitNfse = "company_customers.emit_nfse";
    }

    public static class Uploads
    {
        public const string Manage = "uploads.manage";
    }

    public static class Emails
    {
        public const string Send = "emails.send";
    }

    public static class AggregateApps
    {
        public const string Manage = "aggregate_apps.manage";
        public const string Read = "aggregate_apps.read";
    }

    public static class Sales
    {
        public const string View = "sales.view";
        public const string Create = "sales.create";
        public const string Update = "sales.update";
        public const string Delete = "sales.delete";
    }

    public static class Services
    {
        public const string View = "services.view";
        public const string Create = "services.create";
        public const string Update = "services.update";
        public const string Delete = "services.delete";
    }

    public static class FinancialReports
    {
        public const string View = "financial_reports.view";
    }

    public static class ITAssets
    {
        public const string View = "it_assets.view";
        public const string Create = "it_assets.create";
        public const string Update = "it_assets.update";
        public const string Delete = "it_assets.delete";

        /// <summary>
        /// Permissão à parte, mais restrita que <see cref="View"/>: revela a credencial de acesso
        /// do ativo em texto puro. Só deve ser concedida a quem realmente precisa dela.
        /// </summary>
        public const string RevealPassword = "it_assets.reveal_password";
    }

    public static class HardwareSuppliers
    {
        public const string View = "hardware_suppliers.view";
        public const string Create = "hardware_suppliers.create";
        public const string Update = "hardware_suppliers.update";
        public const string Delete = "hardware_suppliers.delete";
    }

    public static class TransportOrders
    {
        public const string View = "transport_orders.view";
        public const string Create = "transport_orders.create";
        public const string Update = "transport_orders.update";
        public const string Delete = "transport_orders.delete";
    }

    public static class Technicians
    {
        public const string View = "technicians.view";
        public const string Create = "technicians.create";
        public const string Update = "technicians.update";
        public const string Delete = "technicians.delete";
    }

    public static class TechnicalRequests
    {
        public const string View = "technical_requests.view";
        public const string Create = "technical_requests.create";
        public const string Update = "technical_requests.update";
        public const string Delete = "technical_requests.delete";
    }

    /// <summary>
    /// Superusuário do próprio Credence: administrar usuários, papéis e clients
    /// machine-to-machine. Protege os endpoints sob /v1/admin — sem ela, qualquer usuário
    /// autenticado poderia bloquear/desbloquear contas, criar papéis ou emitir credenciais
    /// de máquina (gap descrito em docs/ARCHITECTURE.md).
    /// </summary>
    public static class Identity
    {
        public const string Admin = "identity.admin";
    }

    /// <summary>
    /// Escopo de autoprovisionamento de máquina: permite que um agente (ex.: instalador do
    /// Conductor.Ws) crie seu próprio Client sem precisar de credencial humana, mas só com
    /// permissões da lista <see cref="ProvisionableByMachine"/> — nunca identity.admin nem
    /// qualquer outra fora dessa lista. Ver docs/ARCHITECTURE.md.
    /// </summary>
    public static class Clients
    {
        public const string Provision = "clients.provision";
    }

    /// <summary>
    /// Únicos códigos que um Client com <see cref="Clients.Provision"/> pode conceder a um
    /// Client recém-provisionado. Mantém o raio de dano limitado mesmo que o secret de
    /// provisionamento (compartilhado entre instalações) vaze — quem o possui só consegue
    /// criar clients "de agente de máquina", nunca escalar para identity.admin ou permissões
    /// administrativas do frontend.
    /// </summary>
    public static IReadOnlyList<string> ProvisionableByMachine { get; } =
    [
        Machines.Heartbeat,
        Machines.Report,
        Employees.CheckStatus,
        AggregateApps.Read,
    ];

    public static IReadOnlyList<(string Code, string Description)> All { get; } =
    [
        (Employees.View, "Visualizar funcionários"),
        (Employees.Create, "Cadastrar funcionários"),
        (Employees.Update, "Atualizar funcionários"),
        (Employees.Terminate, "Desligar funcionários"),
        (Employees.ManageFolderAccess, "Gerenciar permissões de pasta de funcionários"),
        (Employees.CheckStatus, "Consultar o próprio status de desligamento (uso por agente de máquina)"),
        (Machines.View, "Visualizar máquinas"),
        (Machines.Create, "Cadastrar máquinas"),
        (Machines.Delete, "Remover máquinas"),
        (Machines.Heartbeat, "Enviar heartbeat e consultar regras de negócio (uso por agente de máquina)"),
        (Machines.Report, "Enviar relatório de hardware (uso por agente de máquina)"),
        (CompanyCustomers.View, "Visualizar clientes"),
        (CompanyCustomers.Create, "Cadastrar clientes"),
        (CompanyCustomers.EmitNfse, "Emitir NFS-e para clientes"),
        (Uploads.Manage, "Gerenciar uploads de arquivos"),
        (Emails.Send, "Enviar e-mails"),
        (AggregateApps.Manage, "Gerenciar aplicativos agregados"),
        (AggregateApps.Read, "Consultar aplicativos agregados (uso por agente de máquina)"),
        (Sales.View, "Visualizar vendas"),
        (Sales.Create, "Cadastrar vendas"),
        (Sales.Update, "Atualizar vendas"),
        (Sales.Delete, "Remover vendas"),
        (Services.View, "Visualizar atendimentos"),
        (Services.Create, "Cadastrar atendimentos"),
        (Services.Update, "Atualizar atendimentos"),
        (Services.Delete, "Remover atendimentos"),
        (FinancialReports.View, "Visualizar relatórios financeiros"),
        (ITAssets.View, "Visualizar ativos de TI"),
        (ITAssets.Create, "Cadastrar ativos de TI"),
        (ITAssets.Update, "Atualizar ativos de TI"),
        (ITAssets.Delete, "Remover ativos de TI"),
        (ITAssets.RevealPassword, "Revelar a credencial de acesso de um ativo de TI em texto puro"),
        (HardwareSuppliers.View, "Visualizar fornecedores de hardware"),
        (HardwareSuppliers.Create, "Cadastrar fornecedores de hardware"),
        (HardwareSuppliers.Update, "Atualizar fornecedores de hardware"),
        (HardwareSuppliers.Delete, "Remover fornecedores de hardware"),
        (TransportOrders.View, "Visualizar corridas de transporte"),
        (TransportOrders.Create, "Cadastrar corridas de transporte"),
        (TransportOrders.Update, "Atualizar corridas de transporte"),
        (TransportOrders.Delete, "Remover corridas de transporte"),
        (Technicians.View, "Visualizar técnicos de TI"),
        (Technicians.Create, "Cadastrar técnicos de TI"),
        (Technicians.Update, "Atualizar técnicos de TI"),
        (Technicians.Delete, "Remover técnicos de TI"),
        (TechnicalRequests.View, "Visualizar chamados técnicos"),
        (TechnicalRequests.Create, "Abrir chamados técnicos"),
        (TechnicalRequests.Update, "Atualizar chamados técnicos"),
        (TechnicalRequests.Delete, "Remover chamados técnicos"),
        (Identity.Admin, "Administrar usuários, papéis e clients (superusuário do Credence)"),
        (Clients.Provision, "Autoprovisionar clients de agente de máquina (uso pelo instalador do Conductor.Ws)"),
    ];
}
