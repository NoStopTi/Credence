using System.Security.Claims;
using SkeletonApp.Api.Extensions.ExtensionConsts;

namespace SkeletonApp.Api.Extensions;

/// <summary>
/// Leitura do usuário autenticado a partir do token. Fonte única: antes cada arquivo de
/// endpoints tinha a sua cópia do mesmo parse de claim, e a lista de nomes de claim aceitos
/// podia divergir entre eles.
/// </summary>
public static class ClaimsPrincipalExtension
{
    /// <summary>
    /// O handler JWT do ASP.NET Core mapeia "sub" para <see cref="ClaimTypes.NameIdentifier"/>,
    /// mas nem sempre (depende de MapInboundClaims) — por isso os dois nomes são tentados.
    /// </summary>
    public static Guid RequireUserId(this HttpContext context)
    {
        var rawId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? context.User.FindFirst(ClaimsPrincipalConst.SubjectClaim)?.Value;

        if (!Guid.TryParse(rawId, out var userId))
            throw new UnauthorizedAccessException(ClaimsPrincipalConst.MissingUserIdMessage);

        return userId;
    }
}
