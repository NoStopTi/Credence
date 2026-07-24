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
}
