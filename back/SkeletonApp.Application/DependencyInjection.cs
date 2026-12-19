using System.Reflection;
using SkeletonApp.Application.SharedContext.Behaviors;
using SkeletonApp.Application.SharedContext.DomainEvents;
using SkeletonApp.Application.SharedContext.Mediator;
using SkeletonApp.Application.UserContext.Settings;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AppMediator = SkeletonApp.Application.SharedContext.Mediator.Mediator;

namespace SkeletonApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.Configure<AppIdentitySettings>(configuration.GetSection(AppIdentitySettings.SectionName));
        services.Configure<LoginPolicySettings>(configuration.GetSection(LoginPolicySettings.SectionName));
        services.Configure<PasswordResetSettings>(configuration.GetSection(PasswordResetSettings.SectionName));
        services.Configure<TwoFactorSettings>(configuration.GetSection(TwoFactorSettings.SectionName));
        services.Configure<EmailConfirmationSettings>(configuration.GetSection(EmailConfirmationSettings.SectionName));

        services.AddScoped<ISender, AppMediator>();

        RegisterHandlers(services, assembly, typeof(IRequestHandler<,>));
        RegisterHandlers(services, assembly, typeof(IDomainEventHandler<>));

        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddValidatorsFromAssembly(assembly);

        return services;
    }

    private static void RegisterHandlers(IServiceCollection services, Assembly assembly, Type openInterface)
    {
        var registrations = assembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == openInterface)
                .Select(i => (Service: i, Implementation: t)));

        foreach (var (service, impl) in registrations)
            services.AddScoped(service, impl);
    }
}
