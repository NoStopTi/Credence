using Credence.Api.Endpoints;
using Credence.Api.Extensions;
using Credence.Api.Middlewares;
using Credence.Application;
using Credence.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

AppExtensions.SetConnectionString();

// JWT settings // Authentication
builder.Services.AddAuthJwt(builder.Configuration);

builder.Services.AddAuthorization();
 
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
app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapAdminEndpoints();
app.MapRoleEndpoints();
app.MapClientEndpoints();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
