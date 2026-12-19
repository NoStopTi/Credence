using SkeletonApp.Application.UserContext.Settings;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

namespace SkeletonApp.Api.Extensions;

public static class AppExtensions
{
    public const string CorsPolicyName = "SkeletonAppCors";

    #region SCALAR_CONFIGURATION
    public static void AddMapScalarApiReference(this WebApplication app)
    {
        var appName = app.Services.GetRequiredService<IOptions<AppIdentitySettings>>().Value.Name;

        app.MapScalarApiReference(options =>
        {
            options.Title = $"{appName} API";
            options.Theme = ScalarTheme.Purple;
            options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
            options.Authentication = new ScalarAuthenticationOptions
            {
                PreferredSecuritySchemes = ["Bearer"]
            };
        });
    }
    #endregion

    #region CROSS_ORIGIN
    /// <summary>
    /// Origens liberadas vêm de "Cors:AllowedOrigins" (appsettings ou variáveis de ambiente
    /// Cors__AllowedOrigins__0, __1, ...) — ex.: a URL do Frontend Angular documentado em
    /// docs/ARCHITECTURE.md. Sem nenhuma origem configurada, a policy não libera nada:
    /// o padrão é seguro por omissão, nunca permissivo (nunca AllowAnyOrigin).
    /// </summary>
    public static void AddCrossOrigin(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options => options.AddPolicy(CorsPolicyName, policy =>
        {
            if (allowedOrigins.Length > 0)
                policy.WithOrigins(allowedOrigins).AllowAnyMethod().AllowAnyHeader();
        }));
    }
    #endregion
}
