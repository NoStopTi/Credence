using Microsoft.OpenApi.Models;

namespace Credence.Api.Extensions;

public static class DocumentationExtension
{
    public static void AddDocumentation(this IServiceCollection services)
    {
       
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, ct) =>
            {
                document.Info = new OpenApiInfo
                {
                    Title = "Credence API",
                    Version = "v1",
                    Description = "API de autenticação e gerenciamento de usuários"
                };

                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Informe o token JWT no formato: Bearer {token}"
                };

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
                    [new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    }] = []
                }
                    ];
                }

                return Task.CompletedTask;
            });
        });

    }




}