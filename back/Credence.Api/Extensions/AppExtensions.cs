using Credence.Application.SharedContext.Configurations;
using Credence.Application.SharedContext.Models;

using Microsoft.AspNetCore.Diagnostics;
using Scalar.AspNetCore;

namespace Credence.Api.Extensions;

public static class AppExtensions
{
    #region CONNECTION_STRING
    public static void SetConnectionString()
    {
        var hom = Environment.GetEnvironmentVariable("homo-credence-cs") ?? string.Empty;
        var dev = Environment.GetEnvironmentVariable("dev-credence-cs") ?? string.Empty;
        var prod = Environment.GetEnvironmentVariable("prod-credence-cs") ?? string.Empty;

        bool resultConectionString = string.IsNullOrEmpty(hom) && string.IsNullOrEmpty(dev) && string.IsNullOrEmpty(prod);

        string connectionString = string.Empty;

        if (resultConectionString)
            throw new InvalidOperationException("Connection strings are not configured in the environment variables.");

        if (!string.IsNullOrEmpty(hom))
            connectionString = hom;
            
        if (!string.IsNullOrEmpty(dev))
            connectionString = dev;
            
        if (!string.IsNullOrEmpty(prod))
            connectionString = prod;
            

        AppSettings.SetConnectionString(connectionString ?? string.Empty);
    }
    #endregion

    #region SCALAR_CONFIGURATION
    public static void AddMapScalarApiReference(this WebApplication app)
    {
        app.MapScalarApiReference(options =>
{
    options.Title = "Credence API";
    options.Theme = ScalarTheme.Purple;
    options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
    options.Authentication = new ScalarAuthenticationOptions
    {
        PreferredSecuritySchemes = ["Bearer"]
    };
});
    }
    #endregion



    // #region CROSS_ORIGIN
    // public static void AddCrossOrigin(this WebApplicationBuilder builder)
    // {
    //     builder.Services.AddCors(
    //         options => options.AddDefaultPolicy(
    //             policy => policy
    //                 .AllowAnyOrigin()
    //                 .AllowAnyMethod()
    //                 .AllowAnyHeader()
    //         )
    //     );
    // }
    // #endregion

    // #region JSON_CONFIGURATION

    // public static void AddJsonConfigurations(this WebApplicationBuilder builder)
    // {
    //     builder.Services.ConfigureHttpJsonOptions(options =>
    //     {
    //         options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    //     });
    // }

    // #endregion

    #region Handle Global Exception
    public static void ExceptionHandler(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(appError =>
        {
            appError.Run(async context =>
            {
                var test = context.Response.StatusCode;

                // context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var contextFeature = context.Features.Get<IExceptionHandlerFeature>();

                if (contextFeature != null)
                {
                    var statusCode = context.Response.StatusCode;
                    var message = contextFeature.Error.Message;
                    var trace = contextFeature.Error.StackTrace;

                    await context.Response.WriteAsJsonAsync(ExceptionWrapper.Create(statusCode, message, trace ?? string.Empty));

                }
            });
        });
    }
    #endregion

}