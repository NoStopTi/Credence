using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.SharedContext.Results;
using Credence.Application.SharedContext.Security;
using Credence.Application.SharedContext.UseCases.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Application.UserContext.Settings;
using Credence.Domain.UserContext.Constants;
using Credence.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace Credence.Application.UserContext.UseCases.ResendEmailConfirmation;

public sealed class Handler(
    IUserRepository userRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    IOptions<EmailConfirmationSettings> emailConfirmationOptions) : ICommandHandler<Command>
{
    private readonly EmailConfirmationSettings _emailConfirmation = emailConfirmationOptions.Value;

    public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserNotFoundException(UserExceptionsConst.UserNotFound);

        if (user.IsEmailConfirmed)
            throw new EmailAlreadyConfirmedException(UserExceptionsConst.EmailAlreadyConfirmed);

        var token = SecureTokenGenerator.Generate();
        user.RequestEmailConfirmation(token, DateTime.UtcNow.AddMinutes(_emailConfirmation.TokenExpirationMinutes));

        await unitOfWork.CommitAsync();

        // Diferente do cadastro, aqui a falha de envio precisa chegar a quem pediu: reenviar o
        // e-mail é a única coisa que a operação faz, então engolir a exceção mostraria sucesso
        // sem que nada tivesse sido entregue.
        await emailService.SendEmailConfirmationAsync(user.Email.Address, user.Name.Value, token, cancellationToken);

        return Result.Success();
    }
}
