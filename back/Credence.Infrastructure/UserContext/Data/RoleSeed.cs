using System.Security.Cryptography;
using System.Text;
using Credence.Domain.UserContext.Constants;

namespace Credence.Infrastructure.UserContext.Data;

/// <summary>
/// Semeia o papel "Administrator" com todas as permissões do catálogo (inclusive
/// <see cref="PermissionsConst.Identity.Admin"/>), usando os mesmos IDs determinísticos de
/// <see cref="PermissionSeed"/> nos vínculos role_permissions. Não semeia nenhum usuário —
/// atribuir este papel ao primeiro administrador é uma etapa manual, documentada no runbook
/// em docs/ARCHITECTURE.md.
/// </summary>
public static class RoleSeed
{
    public const string AdministratorRoleName = "Administrator";
    public static readonly Guid AdministratorRoleId = DeterministicId($"role:{AdministratorRoleName}");

    public static object AdministratorRole { get; } = new { Id = AdministratorRoleId, Name = AdministratorRoleName };

    public static IReadOnlyList<object> AdministratorRolePermissions { get; } =
    [
        .. PermissionsConst.All.Select(p => new
        {
            role_id = AdministratorRoleId,
            permission_id = PermissionSeed.DeterministicId(p.Code)
        })
    ];

    private static Guid DeterministicId(string key)
    {
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(key));
        return new Guid(hash);
    }
}
