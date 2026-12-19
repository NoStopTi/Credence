namespace SkeletonApp.Domain.UserContext.Constants;

/// <summary>
/// Nomes de claim customizadas emitidas no JWT. APIs que consomem o token devem usar exatamente
/// estes nomes ao ler as claims do token validado.
/// </summary>
public static class JwtClaimTypesConst
{
    public const string Permission = "permission";
    public const string ClientName = "client_name";
}
