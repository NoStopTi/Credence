using Credence.Api.Authorization;
using Credence.Api.Endpoints;
using Credence.Api.Extensions;
using Credence.Api.Middlewares;
using Credence.Application;
using Credence.Domain.UserContext.Constants;
using Credence.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// JWT settings // Authentication
builder.Services.AddAuthJwt(builder.Configuration);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(AuthorizationPolicyConst.IdentityAdmin, policy =>
        policy.RequireClaim(JwtClaimTypesConst.Permission, PermissionsConst.Identity.Admin));

builder.Services.AddCrossOrigin(builder.Configuration);

// OpenAPI / Scalar
builder.Services.AddDocumentation();

// Application layers
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// OpenAPI / Scalar
app.MapOpenApi();
app.AddMapScalarApiReference();

app.UseMiddleware<ExceptionMiddleware>();
app.UseCors(AppExtensions.CorsPolicyName);
app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapAdminEndpoints();
app.MapRoleEndpoints();
app.MapClientEndpoints();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
