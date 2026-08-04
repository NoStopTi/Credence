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

### Segredos locais via `back/.env`

Nenhum segredo vive em `appsettings.json` — o `Credence.Api` carrega `back/.env`
automaticamente na inicialização (via `DotNetEnv`, tanto em `Program.cs` quanto em
`DesignTimeDbContextFactory`), então basta copiar o modelo e preencher:

```powershell
cp back/.env.example back/.env
# editar back/.env com os valores reais
```

`back/.env` está no `.gitignore` — nunca é versionado. `back/.env.example` documenta as
chaves esperadas e pode ser versionado com segurança.

### Connection string

A connection string do MySQL **não** vem de `appsettings.json` — vem de uma variável de
ambiente, escolhida por prioridade `prod-credence-cs` > `dev-credence-cs` > `homo-credence-cs`
(a primeira definida vence). Sem nenhuma delas definida, a aplicação falha ao iniciar.
Em desenvolvimento local, defina `dev-credence-cs` em `back/.env`.

Em homologação/produção (fora do fluxo de `.env`), a variável correspondente é definida
diretamente no ambiente (ex.: `docker-compose-homo.yaml`).

### JWT, e-mail e demais segredos

`Authentication:Jwt:SecretKey` e as credenciais SMTP em `appsettings.json` ficam em branco de
propósito. Em desenvolvimento, preencha `Authentication__Jwt__SecretKey` e `Email__*` em
`back/.env` (sintaxe padrão do ASP.NET Core, `__` separa níveis). Em homologação/produção,
defina-as como variáveis de ambiente reais no ambiente de deploy — nunca editando o
`appsettings.json` versionado.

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
