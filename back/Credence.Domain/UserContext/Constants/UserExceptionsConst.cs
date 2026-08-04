namespace Credence.Domain.UserContext.Constants;

public static class UserExceptionsConst
{
    public const string UserAlreadyExists = "Já existe um usuário cadastrado com este e-mail.";
    public const string UserNotFound = "Usuário não encontrado.";
    public const string InvalidCredentials = "E-mail ou senha inválidos.";
    public const string UserTemporarilyLocked = "Sua conta foi temporariamente bloqueada por excesso de tentativas. Tente novamente mais tarde.";
    public const string UserPermanentlyLocked = "Sua conta está bloqueada. Entre em contato com o suporte.";
    public const string PasswordExpired = "Sua senha expirou. Por favor, redefina sua senha.";
    public const string TwoFactorCodeInvalid = "Código de verificação inválido.";
    public const string TwoFactorTemporaryTokenInvalid = "Sessão de verificação inválida ou expirada. Faça login novamente.";
    public const string TwoFactorAlreadyEnabled = "A autenticação de dois fatores já está ativada.";
    public const string TwoFactorNotEnabled = "A autenticação de dois fatores não está ativada.";
    public const string PasswordResetTokenInvalid = "O link de redefinição de senha é inválido.";
    public const string PasswordResetTokenExpired = "O link de redefinição de senha expirou. Solicite um novo.";
    public const string RefreshTokenInvalid = "Sessão inválida ou expirada. Faça login novamente.";
    public const string EmailNullOrEmpty = "O e-mail não pode ser nulo ou vazio.";
    public const string EmailInvalid = "Formato de e-mail inválido.";
    public const string TooManyFailedAttempts = "Conta bloqueada temporariamente por excesso de tentativas de login malsucedidas.";
    public const string EmailNotConfirmed = "Seu e-mail ainda não foi confirmado. Verifique sua caixa de entrada.";
    public const string EmailConfirmationTokenInvalid = "O link de confirmação de e-mail é inválido.";
    public const string EmailConfirmationTokenExpired = "O link de confirmação de e-mail expirou. Solicite um novo.";
    public const string RoleNotFound = "Papel não encontrado.";
    public const string RoleAlreadyExists = "Já existe um papel cadastrado com este nome.";
    public const string PermissionNotFound = "Permissão não encontrada.";
    public const string ClientNotFound = "Client não encontrado.";
    public const string ClientAlreadyExists = "Já existe um client cadastrado com este ClientId.";
    public const string InvalidClientCredentials = "ClientId ou client secret inválidos.";
    public const string ClientInactive = "Este client foi revogado.";
    public const string PermissionNotAllowedForProvisioning = "Uma ou mais permissões solicitadas não podem ser concedidas via autoprovisionamento.";
}
