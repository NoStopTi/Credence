# Credence.Api

Serviço de identidade (Auth API) — autentica usuários humanos (frontend) e clientes
machine-to-machine (ex.: `Conductor.Ws`), emitindo JWTs consumidos por outras APIs do
ecossistema (hoje: `CustomerEmployeeAC.Api`, num repositório separado).

## Stack

- .NET 9 / ASP.NET Core Minimal APIs
- Clean Architecture: `Credence.Domain` / `Credence.Application` / `Credence.Infrastructure` / `Credence.Api`
- MySQL via `Pomelo.EntityFrameworkCore.MySql`
- Mediator próprio (sem MediatR) em `Credence.Application/SharedContext/Mediator`
- `FluentValidation`, `BCrypt.Net-Next`, `Otp.NET` (2FA/TOTP), `MailKit` (e-mail), `System.IdentityModel.Tokens.Jwt`

## Build & Run

```powershell
dotnet build Credence.sln
dotnet run --project Credence.Api
```

Requer um MySQL acessível via `ConnectionStrings:DefaultConnection` (`appsettings.json`) e as
migrations aplicadas:

```powershell
dotnet ef database update --project Credence.Infrastructure --startup-project Credence.Api
```

## Documentação

A arquitetura completa de autenticação/autorização — fluxos, catálogo de permissões,
referência de endpoints e runbook de provisionamento de máquinas — está em
[`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md).

## Migrations

| Migration | O que adiciona |
|---|---|
| `AddEmailConfirmation` | confirmação de e-mail no cadastro de usuário |
| `AddRolesAndPermissions` | `roles`, `permissions`, `user_roles`, `role_permissions` + seed das 13 permissões iniciais |
| `AddClients` | `clients`, `client_permissions` (credenciais machine-to-machine) + seed das 4 permissões de máquina |
