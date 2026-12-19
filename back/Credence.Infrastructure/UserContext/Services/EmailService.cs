using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.Settings;
using Credence.Infrastructure.UserContext.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Credence.Infrastructure.UserContext.Services;

public sealed class EmailService(
    IOptions<EmailSettings> emailOptions,
    IOptions<AppIdentitySettings> appIdentityOptions) : IEmailService
{
    private readonly EmailSettings _settings = emailOptions.Value;
    private readonly AppIdentitySettings _appIdentity = appIdentityOptions.Value;

    public async Task SendEmailConfirmationAsync(string toEmail, string toName, string confirmationToken, CancellationToken cancellationToken = default)
        => await SendAsync(toEmail, toName,
            EmailServiceConst.Subjects.EmailConfirmation,
            string.Format(EmailServiceConst.Bodies.EmailConfirmation, toName, confirmationToken),
            cancellationToken);

    public async Task SendPasswordResetAsync(string toEmail, string toName, string resetToken, CancellationToken cancellationToken = default)
        => await SendAsync(toEmail, toName,
            EmailServiceConst.Subjects.PasswordReset,
            string.Format(EmailServiceConst.Bodies.PasswordReset, toName, resetToken),
            cancellationToken);

    public async Task SendWelcomeAsync(string toEmail, string toName, CancellationToken cancellationToken = default)
        => await SendAsync(toEmail, toName,
            string.Format(EmailServiceConst.Subjects.Welcome, _appIdentity.Name),
            string.Format(EmailServiceConst.Bodies.Welcome, toName),
            cancellationToken);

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

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }
}
