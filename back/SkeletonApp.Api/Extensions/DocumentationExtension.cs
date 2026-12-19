using SkeletonApp.Application.UserContext.Settings;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;

namespace SkeletonApp.Api.Extensions;

public static class DocumentationExtension
{
    public static void AddDocumentation(this IServiceCollection services)
    {
       
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, ct) =>
            {
                var appName = context.ApplicationServices
                    .GetRequiredService<IOptions<AppIdentitySettings>>().Value.Name;

                document.Info = new OpenApiInfo
                {
                    Title = $"{appName} API",
                    Version = "v1",
                    Description = "API de autenticação e gerenciamento de usuários"
                };

                document.AddComponent<IOpenApiSecurityScheme>("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Informe o token JWT no formato: Bearer {token}"
                });

                return Task.CompletedTask;
            });

            options.AddOperationTransformer((operation, context, ct) =>
            {
                var authorizeData = context.Description.ActionDescriptor.EndpointMetadata
                    .OfType<Microsoft.AspNetCore.Authorization.IAuthorizeData>()
                    .ToList();

                if (authorizeData.Count > 0)
                {
                    operation.Security =
                    [
                        new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
                        }
                    ];
                }

                return Task.CompletedTask;
            });
        });

    }




}