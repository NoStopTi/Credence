using Credence.Application.SharedContext.Configurations;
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
        // var connectionString = configuration.GetConnectionString("DefaultConnection")
        //     ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        var dev = Environment.GetEnvironmentVariable("dev-credence-cs") ?? string.Empty;

        // var connectionString = AppSettings.ConnectionStringValue;
        var connectionString = dev;

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
                mysql => mysql.MigrationsAssembly("Credence.Infrastructure")));

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));



        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));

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
}
