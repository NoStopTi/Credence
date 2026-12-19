using SkeletonApp.Domain.SharedContext.Permissions;

namespace SkeletonApp.Domain.UserContext.Constants;

/// <summary>
/// Códigos de permissão emitidos como claim "permission" no JWT. É o contrato entre esta API
/// (emissora) e qualquer API consumidora que valide o token. Aqui ficam só as permissões do
/// login; as do sistema construído sobre esta base vivem em <see cref="SystemPermissionsConst"/>.
/// </summary>
public static class PermissionsConst
{
    /// <summary>
    /// Separador entre o grupo e a ação dentro de um código de permissão ("orders.view").
    /// A listagem de permissões usa esta constante para derivar o grupo exibido na UI.
    /// </summary>
    public const char CodeGroupSeparator = '.';

    /// <summary>
    /// Administrar usuários, papéis e clients machine-to-machine. Protege os endpoints sob
    /// /v1/admin — sem ela, qualquer usuário autenticado poderia bloquear contas, criar papéis
    /// ou emitir credenciais de máquina.
    /// </summary>
    public static class Identity
    {
        public const string Admin = "identity.admin";
    }

    public static IReadOnlyList<(string Code, string Description)> All { get; } =
    [
        (Identity.Admin, "Administrar usuários, papéis e clients"),
        .. SystemPermissionsConst.All,
    ];
}
