namespace SkeletonApp.Application.UserContext.Services.Abstractions;

public interface IEmailService
{
    Task SendEmailConfirmationAsync(string toEmail, string toName, string confirmationToken, CancellationToken cancellationToken = default);
    Task SendPasswordResetAsync(string toEmail, string toName, string resetToken, CancellationToken cancellationToken = default);
    Task SendWelcomeAsync(string toEmail, string toName, CancellationToken cancellationToken = default);
}
