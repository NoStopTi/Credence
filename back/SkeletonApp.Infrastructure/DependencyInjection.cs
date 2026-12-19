using SkeletonApp.Application.SharedContext.DomainEvents;
using SkeletonApp.Application.SharedContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Repositories.Abstractions;
using SkeletonApp.Application.UserContext.Services.Abstractions;
using SkeletonApp.Domain.SharedContext.Security;
using SkeletonApp.Infrastructure.SharedContext.Data;
using SkeletonApp.Infrastructure.SharedContext.DomainEvents;
using SkeletonApp.Infrastructure.UserContext.Repositories;
using SkeletonApp.Infrastructure.UserContext.Services;
using SkeletonApp.Infrastructure.UserContext.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SkeletonApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DatabaseConst.ConnectionName)
            ?? throw new InvalidOperationException(DatabaseConst.ConnectionStringMissingMessage);

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
                mysql => mysql.MigrationsAssembly("SkeletonApp.Infrastructure")));

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));

        ValidateJwtSecretKey(configuration);

        // Built here, not by the container, so that a bad key stops the startup.
        services.AddSingleton<IEncryptionKeyProvider>(new EncryptionKeyProvider(configuration));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<ITwoFactorService, TwoFactorService>();

        return services;
    }

    /// <summary>
    /// "configuration" já mescla appsettings.json com variáveis de ambiente (inclusive as
    /// carregadas do arquivo .env pelo DotNetEnv) — não há necessidade de ler o .env de novo aqui,
    /// só de falhar cedo e com uma mensagem clara caso o segredo não exista em nenhuma das fontes.
    /// Sem isso, um SecretKey vazio só quebra (com erro críptico) no primeiro login/2FA.
    /// </summary>
    private static void ValidateJwtSecretKey(IConfiguration configuration)
    {
        var secretKey = configuration[$"{JwtSettings.SectionName}:{nameof(JwtSettings.SecretKey)}"];
        if (string.IsNullOrWhiteSpace(secretKey) || secretKey.Length < 32)
            throw new InvalidOperationException(
                "Authentication:Jwt:SecretKey não configurado (mínimo 32 caracteres). " +
                "Defina Authentication__Jwt__SecretKey no arquivo .env (ou como variável de ambiente real em homologação/produção).");
    }

}
