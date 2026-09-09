using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.Security;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.Settings;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Entities;
using Credence.Domain.UserContext.Exceptions;
using Credence.Domain.UserContext.ValueObjects;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Credence.Application.UserContext.UseCases.CreateUser;

public sealed class Handler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IPasswordHasher passwordHasher,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    IOptions<LoginPolicySettings> loginPolicyOptions,
    IOptions<EmailConfirmationSettings> emailConfirmationOptions,
    ILogger<Handler> logger) : ICommandHandler<Command, Response>
{
    private readonly LoginPolicySettings _loginPolicy = loginPolicyOptions.Value;
    private readonly EmailConfirmationSettings _emailConfirmation = emailConfirmationOptions.Value;

    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
    {
        var emailAlreadyExists = await userRepository.ExistsByEmailAsync(request.Email, cancellationToken);
        if (emailAlreadyExists)
            throw new UserAlreadyExistsException(UserExceptionsConst.UserAlreadyExists);

        var roles = await roleRepository.FindByIdsAsync([.. request.RoleIds.Distinct()], cancellationToken);
        if (roles.Count != request.RoleIds.Distinct().Count())
            throw new RoleNotFoundException(UserExceptionsConst.RoleNotFound);

        var generatedPassword = string.IsNullOrWhiteSpace(request.Password)
            ? SecureTokenGenerator.GenerateTemporaryPassword()
            : null;

        var rawPassword = generatedPassword ?? request.Password!;
        var email = Email.Create(request.Email);
        var passwordHash = passwordHasher.Hash(rawPassword);
        var passwordExpiresAt = DateTime.UtcNow.AddDays(_loginPolicy.PasswordExpirationDays);

        var user = User.Create(request.Name, email, passwordHash, passwordExpiresAt);
        user.SetRoles(roles);

        string? confirmationToken = null;

        if (request.ConfirmEmail)
        {
            user.ConfirmEmailAdministratively();
        }
        else
        {
            confirmationToken = SecureTokenGenerator.Generate();
            user.RequestEmailConfirmation(
                confirmationToken,
                DateTime.UtcNow.AddMinutes(_emailConfirmation.TokenExpirationMinutes));
        }

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.CommitAsync();

        if (confirmationToken is not null)
            await TrySendConfirmationAsync(user, confirmationToken, cancellationToken);

        return Result.Success(new Response(
            user.Id,
            user.Name.Value,
            user.Email.Address,
            user.IsEmailConfirmed,
            generatedPassword,
            [.. user.Roles.Select(r => r.Name.Value)]));
    }

    /// <summary>
    /// A falha no envio não desfaz a criação: o usuário já existe e o administrador pode
    /// reenviar a confirmação depois. Só o log registra o problema.
    /// </summary>
    private async Task TrySendConfirmationAsync(User user, string token, CancellationToken cancellationToken)
    {
        try
        {
            await emailService.SendEmailConfirmationAsync(user.Email.Address, user.Name.Value, token, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send confirmation email to {Email} for user {UserId}", user.Email.Address, user.Id);
        }
    }
}
