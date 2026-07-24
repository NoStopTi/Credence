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
- `Credence.Domain.Tests` (xUnit) — testes unitários da camada de domínio

## Configuração obrigatória

### Connection string (variáveis de ambiente, não `appsettings.json`)

A connection string do MySQL **não** vem de `appsettings.json` — vem de uma variável de
ambiente, escolhida por prioridade `prod-credence-cs` > `dev-credence-cs` > `homo-credence-cs`
(a primeira definida vence). Sem nenhuma delas definida, a aplicação falha ao iniciar.

```powershell
$env:dev-credence-cs = "Server=localhost;Port=3306;Database=credence;User=root;Password=your_password;"
```

O bloco `ConnectionStrings:DefaultConnection` em `appsettings.json` é só um exemplo de formato —
não é lido pelo código.

### JWT, e-mail e demais segredos

`Authentication:Jwt:SecretKey` e as credenciais SMTP em `appsettings.json` são placeholders.
Em homologação/produção, sobrescreva via variáveis de ambiente usando a sintaxe padrão do
ASP.NET Core (`__` separa níveis), nunca editando o `appsettings.json` versionado:

```powershell
$env:Authentication__Jwt__SecretKey = "<segredo forte, >= 32 caracteres>"
$env:Email__Password = "<senha SMTP real>"
```

### CORS

Origens do frontend liberadas via `Cors:AllowedOrigins` (array). Sem nenhuma origem
configurada, nenhuma é liberada — não existe fallback permissivo. Em desenvolvimento,
`appsettings.Development.json` já libera `http://localhost:4200`.

## Build, testes & run

```powershell
dotnet build Credence.sln
dotnet test Credence.Domain.Tests
dotnet run --project Credence.Api
```

Requer as migrations aplicadas (usa a mesma variável de ambiente da connection string):

```powershell
dotnet ef database update --project Credence.Infrastructure --startup-project Credence.Api
```

## Documentação

A arquitetura completa de autenticação/autorização — fluxos, catálogo de permissões,
referência de endpoints, o runbook de provisionamento de máquinas e o de bootstrap do
primeiro administrador — está em [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md).

O histórico da revisão de arquitetura/segurança que corrigiu os problemas encontrados neste
repositório está em [`docs/AUDIT.md`](docs/AUDIT.md).

## Migrations

| Migration | O que adiciona |
|---|---|
| `20260724003000_first` | schema completo inicial (`users`, `roles`, `permissions`, `clients` e tabelas de junção) + seed das 17 permissões do catálogo |
| `20260724010000_AddIdentityAdminRole` | permissão `identity.admin` + papel `Administrator` (com todas as permissões) — ver runbook de bootstrap em `docs/ARCHITECTURE.md` |
