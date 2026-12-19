using SkeletonApp.Domain.UserContext.Constants;

namespace SkeletonApp.Application.UserContext.UseCases.LockUser;

public static class LockUserValidatorConst
{
    public const string ReasonRequired = "O motivo do bloqueio é obrigatório.";
    public static readonly string ReasonMaxLength = $"O motivo deve ter no máximo {UserConst.LockReason.MaxLength} caracteres.";
}
