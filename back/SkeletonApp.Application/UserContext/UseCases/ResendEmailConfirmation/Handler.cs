using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.SharedContext.Results;
using SkeletonApp.Application.SharedContext.Security;
using SkeletonApp.Application.SharedContext.UseCases.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Application.UserContext.Settings;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Domain.UserContext.Exceptions;
using Microsoft.Extensions.Options;

namespace SkeletonApp.Application.UserContext.UseCases.ResendEmailConfirmation;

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
