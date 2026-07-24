namespace Credence.Infrastructure.UserContext.Services;

public static class EmailServiceConst
{
    public static class Subjects
    {
        public const string EmailConfirmation = "Confirme seu e-mail";
        public const string PasswordReset = "Redefinição de senha";
        public const string Welcome = "Bem-vindo ao Credence!";
    }

    public static class Bodies
    {
        public const string EmailConfirmation = """
            <p>Olá, {0}!</p>
            <p>Obrigado por se cadastrar. Use o token abaixo para confirmar seu e-mail:</p>
            <p><strong>{1}</strong></p>
            <p>Este token expira em 60 minutos. Se você não criou uma conta, ignore este e-mail.</p>
            """;

        public const string PasswordReset = """
            <p>Olá, {0}!</p>
            <p>Recebemos uma solicitação para redefinir a senha da sua conta.</p>
            <p>Use o token abaixo para redefinir sua senha:</p>
            <p><strong>{1}</strong></p>
            <p>Este link expira em 30 minutos. Se você não solicitou a redefinição, ignore este e-mail.</p>
            """;

        public const string Welcome = """
            <p>Olá, {0}!</p>
            <p>Sua conta foi criada com sucesso. Seja bem-vindo!</p>
            """;
    }
}
