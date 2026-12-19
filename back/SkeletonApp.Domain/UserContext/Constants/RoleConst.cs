namespace SkeletonApp.Domain.UserContext.Constants;

public static class RoleConst
{
    /// <summary>
    /// Nome do papel semeado com todas as permissões do catálogo. É a fonte única desse nome:
    /// o seed da Infrastructure e as travas de "papel protegido" da Application referenciam
    /// esta constante em vez de repetir o literal.
    /// </summary>
    public const string AdministratorName = "Administrator";
}
