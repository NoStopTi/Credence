namespace Credence.Api.Authorization;

public static class AuthorizationPolicyConst
{
    /// <summary>
    /// Exige a claim "permission" = identity.admin. Protege os endpoints de administração
    /// de identidade (bloquear/desbloquear usuário, papéis, clients) — antes desta policy,
    /// esses endpoints usavam apenas .RequireAuthorization() genérico, liberado para
    /// qualquer usuário autenticado (gap descrito em docs/ARCHITECTURE.md).
    /// </summary>
    public const string IdentityAdmin = "IdentityAdmin";

    /// <summary>
    /// Exige a claim "permission" = clients.provision. Protege o endpoint de
    /// autoprovisionamento de máquina (POST /v1/provisioning/clients) — deliberadamente
    /// separada de IdentityAdmin, para que o secret de provisionamento (compartilhado entre
    /// instalações do Conductor.Ws) nunca precise da permissão de superusuário.
    /// </summary>
    public const string ClientsProvision = "ClientsProvision";
}
