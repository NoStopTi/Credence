using Credence.Application.SharedContext.DomainEvents;
using Credence.Application.SharedContext.Repositories.Abstractions;
using Credence.Application.UserContext.Repositories.Abstractions;
using Credence.Application.UserContext.Services.Abstractions;
using Credence.Infrastructure.SharedContext.Data;
using Credence.Infrastructure.SharedContext.DomainEvents;
using Credence.Infrastructure.UserContext.Repositories;
using Credence.Infrastructure.UserContext.Services;
using Credence.Infrastructure.UserContext.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Credence.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = ResolveConnectionString();

        // DebugConnectionString();

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
                mysql => mysql.MigrationsAssembly("Credence.Infrastructure")));

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));

        ValidateJwtSecretKey(configuration);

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
    /// Mesma ordem de prioridade usada por <c>DesignTimeDbContextFactory</c> (prod > dev > homo),
    /// para que "dotnet ef" e o runtime real resolvam a mesma connection string em cada ambiente.
    /// Antes desta correção, este método lia apenas "dev-credence-cs" — em homologação/produção
    /// o app subia com uma connection string vazia e falhava no primeiro acesso ao banco.
    /// </summary>
    private static string ResolveConnectionString() =>
        Environment.GetEnvironmentVariable("prod-credence-cs")
        ?? Environment.GetEnvironmentVariable("dev-credence-cs")
        ?? Environment.GetEnvironmentVariable("homo-credence-cs")
        ?? throw new InvalidOperationException(
            "Connection strings are not configured in the environment variables (prod-credence-cs / dev-credence-cs / homo-credence-cs).");

    /// <summary>
    /// "configuration" já mescla appsettings.json com variáveis de ambiente (inclusive as
    /// carregadas de back/.env pelo DotNetEnv) — não há necessidade de ler o .env de novo aqui,
    /// só de falhar cedo e com uma mensagem clara caso o segredo não exista em nenhuma das fontes.
    /// Sem isso, um SecretKey vazio só quebra (com erro críptico) no primeiro login/2FA.
    /// </summary>
    private static void ValidateJwtSecretKey(IConfiguration configuration)
    {
        var secretKey = configuration[$"{JwtSettings.SectionName}:{nameof(JwtSettings.SecretKey)}"];
        if (string.IsNullOrWhiteSpace(secretKey) || secretKey.Length < 32)
            throw new InvalidOperationException(
                "Authentication:Jwt:SecretKey não configurado (mínimo 32 caracteres). " +
                "Defina Authentication__Jwt__SecretKey em back/.env (ou como variável de ambiente real em homologação/produção).");
    }


    // private static void DebugConnectionString()
    // {
    //     var result = Environment.GetEnvironmentVariable("prod-credence-cs");
    //     var result1 = Environment.GetEnvironmentVariable("dev-credence-cs");
    //     var result2 = Environment.GetEnvironmentVariable("homo-credence-cs");


    //     var f = "";
    // }
}
