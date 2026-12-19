namespace SkeletonApp.Api.Endpoints;

public static class AdminEndpointConst
{
    public static class Routes
    {
        public const string Group = "/v1/admin/users";
        public const string List = "";
        public const string Item = "/{id:guid}";
        public const string Create = "";
        public const string Lock = "/{id:guid}/lock";
        public const string Unlock = "/{id:guid}/unlock";
        public const string Roles = "/{id:guid}/roles";
        public const string ResetPassword = "/{id:guid}/password/reset";
        public const string ResendConfirmation = "/{id:guid}/email/resend-confirmation";
        public const string ConfirmEmail = "/{id:guid}/email/confirm";
        public const string RevokeSessions = "/{id:guid}/sessions/revoke";
        public const string DisableTwoFactor = "/{id:guid}/two-factor";
        public const string UserLocation = "/v1/admin/users/";
    }

    public static class Tags
    {
        public const string Admin = "Admin";
    }

    public static class Messages
    {
        public const string UserLocked = "Usuário bloqueado com sucesso.";
        public const string UserUnlocked = "Usuário desbloqueado com sucesso.";
        public const string UserDeleted = "Usuário removido com sucesso.";
        public const string ConfirmationResent = "Link de confirmação reenviado com sucesso.";
        public const string EmailConfirmed = "E-mail confirmado manualmente com sucesso.";
        public const string SessionsRevoked = "Sessões do usuário encerradas com sucesso.";
        public const string TwoFactorDisabled = "Autenticação de dois fatores desativada para o usuário.";
    }
}
