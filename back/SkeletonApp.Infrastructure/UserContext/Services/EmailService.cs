using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.Settings;
using SkeletonApp.Infrastructure.UserContext.Settings;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net;

namespace SkeletonApp.Infrastructure.UserContext.Services;

public sealed class EmailService(
    IOptions<EmailSettings> emailOptions,
    IOptions<AppIdentitySettings> appIdentityOptions,
    IOptions<EmailConfirmationSettings> emailConfirmationOptions,
    IOptions<PasswordResetSettings> passwordResetOptions) : IEmailService
{
    private readonly EmailSettings _settings = emailOptions.Value;
    private readonly AppIdentitySettings _appIdentity = appIdentityOptions.Value;
    private readonly EmailConfirmationSettings _emailConfirmation = emailConfirmationOptions.Value;
    private readonly PasswordResetSettings _passwordReset = passwordResetOptions.Value;

    public async Task SendEmailConfirmationAsync(string toEmail, string toName, string confirmationToken, CancellationToken cancellationToken = default)
        => await SendAsync(toEmail, toName,
            EmailServiceConst.Subjects.EmailConfirmation,
            string.Format(EmailServiceConst.Bodies.EmailConfirmation,
                WebUtility.HtmlEncode(toName),
                BuildLink(EmailServiceConst.Links.ConfirmEmailPath, confirmationToken),
                _emailConfirmation.TokenExpirationMinutes),
            cancellationToken);

    public async Task SendPasswordResetAsync(string toEmail, string toName, string resetToken, CancellationToken cancellationToken = default)
        => await SendAsync(toEmail, toName,
            EmailServiceConst.Subjects.PasswordReset,
            string.Format(EmailServiceConst.Bodies.PasswordReset,
                WebUtility.HtmlEncode(toName),
                BuildLink(EmailServiceConst.Links.ResetPasswordPath, resetToken),
                _passwordReset.TokenExpirationMinutes),
            cancellationToken);

    public async Task SendWelcomeAsync(string toEmail, string toName, CancellationToken cancellationToken = default)
        => await SendAsync(toEmail, toName,
            string.Format(EmailServiceConst.Subjects.Welcome, _appIdentity.Name),
            string.Format(EmailServiceConst.Bodies.Welcome, WebUtility.HtmlEncode(toName)),
            cancellationToken);

    private string BuildLink(string path, string token) =>
        $"{_appIdentity.PublicUrl.TrimEnd('/')}{path}?{EmailServiceConst.Links.TokenParameter}={Uri.EscapeDataString(token)}";

    private async Task SendAsync(string toEmail, string toName, string subject, string htmlBody, CancellationToken cancellationToken)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlBody };

        using var client = new SmtpClient();
        await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort,
            _settings.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None,
            cancellationToken);

        if (!string.IsNullOrEmpty(_settings.Username))
            await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);

        await client.SendAsync(new SendRequest(message), cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }
}
