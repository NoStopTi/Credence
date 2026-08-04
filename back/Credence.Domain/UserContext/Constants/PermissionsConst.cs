namespace Credence.Domain.UserContext.Constants;

/// <summary>
/// Códigos de permissão emitidos como claim "permission" no JWT.
/// Este é o contrato entre a Credence.Api (emissor) e qualquer API consumidora
/// (ex.: CustomerEmployeeAC.Api) que valide o token — os códigos devem
/// permanecer sincronizados manualmente até existir um pacote de contratos compartilhado.
/// </summary>
public static class PermissionsConst
{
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
        (Uploads.Manage, "Gerenciar uploads de arquivos"),
        (Emails.Send, "Enviar e-mails"),
        (AggregateApps.Manage, "Gerenciar aplicativos agregados"),
        (AggregateApps.Read, "Consultar aplicativos agregados (uso por agente de máquina)"),
        (Identity.Admin, "Administrar usuários, papéis e clients (superusuário do Credence)"),
        (Clients.Provision, "Autoprovisionar clients de agente de máquina (uso pelo instalador do Conductor.Ws)"),
    ];
}
