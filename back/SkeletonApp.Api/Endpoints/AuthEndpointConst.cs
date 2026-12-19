namespace SkeletonApp.Api.Endpoints;

public static class AuthEndpointConst
{
    public static class Routes
    {
        public const string Group = "/v1/auth";
        public const string TwoFactorGroup = "/v1/auth/two-factor";
        public const string Register = "/register";
        public const string ConfirmEmail = "/confirm-email";
        public const string Login = "/login";
        public const string Token = "/token";
        public const string Refresh = "/refresh";
        public const string PasswordResetRequest = "/password/reset-request";
        public const string PasswordReset = "/password/reset";
        public const string TwoFactorSetup = "/setup";
        public const string TwoFactorConfirm = "/confirm";
        public const string TwoFactorVerify = "/verify";
        public const string TwoFactorDisable = "/disable";
        public const string UserLocation = "/v1/users/";
    }

    public static class Tags
    {
        public const string Auth = "Auth";
        public const string TwoFactor = "Two-Factor";
    }

    public static class Messages
    {
        public const string EmailConfirmed = "E-mail confirmado com sucesso. Você já pode fazer login.";
        public const string PasswordResetRequested = "Se o e-mail existir, você receberá as instruções em breve.";
        public const string PasswordReset = "Senha redefinida com sucesso.";
        public const string TwoFactorEnabled = "Autenticação de dois fatores ativada com sucesso.";
        public const string TwoFactorDisabled = "Autenticação de dois fatores desativada com sucesso.";
        public const string ClientCredentialsGrantType = "client_credentials";
    }
}
