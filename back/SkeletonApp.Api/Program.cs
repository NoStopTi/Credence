using SkeletonApp.Api.Endpoints;
using SkeletonApp.Api.Extensions;
using SkeletonApp.Api.Middlewares;
using SkeletonApp.Application;
using SkeletonApp.Domain.UserContext.Constants;
using SkeletonApp.Infrastructure;
using SkeletonApp.Infrastructure.SharedContext.Data;
using DotNetEnv;

// Loads back/.env (walks up from the working directory) into process
// environment variables so secrets never need to live in appsettings.json.
Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// The database environment (DEV/HOM/PRO) is always chosen explicitly, never inferred.
var databaseEnvironment = builder.Configuration[DatabaseConst.EnvironmentVariable];

if (string.IsNullOrWhiteSpace(databaseEnvironment))
    throw new InvalidOperationException(DatabaseConst.EnvironmentMissingMessage);

builder.UseConnectionString(DatabaseConst.AppName, databaseEnvironment, DatabaseConst.ConfigurationKey);

// JWT settings // Authentication
builder.Services.AddAuthJwt(builder.Configuration);

var authorization = builder.Services.AddAuthorizationBuilder();

foreach (var (code, _) in PermissionsConst.All)
    authorization.AddPolicy(code, policy => policy.RequireClaim(JwtClaimTypesConst.Permission, code));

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
app.MapProfileEndpoints();
app.MapAdminEndpoints();
app.MapRoleEndpoints();
app.MapClientEndpoints();
app.MapPermissionEndpoints();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
