namespace SkeletonApp.Infrastructure.UserContext.Services;

public static class EmailServiceConst
{
    public static class Subjects
    {
        public const string EmailConfirmation = "Confirme seu e-mail";
        public const string PasswordReset = "Redefinição de senha";
        public const string Welcome = "Bem-vindo ao {0}!";
    }

    /// <summary>Paths of the front-end screens that read the token from the query string.</summary>
    public static class Links
    {
        public const string ConfirmEmailPath = "/auth/confirm-email";
        public const string ResetPasswordPath = "/auth/reset-password";
        public const string TokenParameter = "token";
    }

    public static class Bodies
    {
        public const string EmailConfirmation = """
            <p>Olá, {0}!</p>
            <p>Obrigado por se cadastrar. Confirme seu e-mail pelo link abaixo:</p>
            <p><a href="{1}">{1}</a></p>
            <p>Este link expira em {2} minutos. Se você não criou uma conta, ignore este e-mail.</p>
            """;

        public const string PasswordReset = """
            <p>Olá, {0}!</p>
            <p>Recebemos uma solicitação para redefinir a senha da sua conta.</p>
            <p>Escolha uma nova senha pelo link abaixo:</p>
            <p><a href="{1}">{1}</a></p>
            <p>Este link expira em {2} minutos. Se você não solicitou a redefinição, ignore este e-mail.</p>
            """;

        public const string Welcome = """
            <p>Olá, {0}!</p>
            <p>Sua conta foi criada com sucesso. Seja bem-vindo!</p>
            """;
    }
}
