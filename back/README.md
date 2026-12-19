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
`appsettings.Development.json` já libera `http://localhost:5371` (ng serve) e `http://localhost:4200`.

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

### Stack local em Docker

`docker-compose-local.yaml` sobe `Credence.Api` + MySQL + o front Angular:

```powershell
docker network create nsti-local     # uma vez só — compartilhada com o stack do CustomerEmployeeAC
docker compose -f docker-compose-local.yaml up -d --build
# Front -> http://localhost:5371
# API   -> http://localhost:5370   (health em /health)
# MySQL -> localhost:3308          (schema DEV)
docker compose -f docker-compose-local.yaml down      # -v também apaga o volume do banco
```

O front usa URL relativa (`API_BASE_URL` = `''`) e o nginx dele (`front/nginx.conf`) faz proxy de
`/v1/` e `/health` para `credence-app` — nome do compose de homologação, que aqui existe como
**alias de rede** do `credence-api-local`. Nada no front precisou mudar.

A rede `nsti-local` existe porque o front do `CustomerEmployeeAC` chama esta API direto
(login/2FA/refresh). Ver `nsti/customerEmployeeAC/docs/LOCAL_DOCKER.md`.

O container recebe **só** `dev-credence-cs` (apontando para `credence-db-local`);
`prod-credence-cs`/`homo-credence-cs` ficam de fora de propósito, porque
`ResolveConnectionString()` prioriza prod > dev > homo e o valor de prod em `back/.env`
aponta para o host de homologação.

A API não roda migration no startup. Com o stack no ar, aplique a partir do host — a porta 3308
é justamente a que `dev-credence-cs` já espera:

```powershell
dotnet ef database update --project Credence.Infrastructure --startup-project Credence.Api `
  --connection "Server=localhost;Port=3308;Database=DEV;User=credence_prod;Password=<DB_USER_HOMO_PASS do .env>"
```

> `--connection` é necessário porque o `DesignTimeDbContextFactory` também prioriza
> `prod-credence-cs`. Ele já **não** detecta mais a versão do servidor conectando no banco
> (`MySqlServerVersion` fixo em 8.0.36, sobrescrevível por `credence__server__version`), então
> gerar/aplicar migration não exige que o banco de maior prioridade esteja no ar.

## Documentação

A arquitetura completa de autenticação/autorização — fluxos, catálogo de permissões,
referência de endpoints, o runbook de provisionamento de máquinas e o de bootstrap do
primeiro administrador — está em [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md).

O histórico da revisão de arquitetura/segurança que corrigiu os problemas encontrados neste
repositório está em [`docs/AUDIT.md`](docs/AUDIT.md).

## Migrations

| Migration | O que adiciona |
|---|---|
| `20260728202535_first` | schema completo inicial (`IAM_users`, `IAM_roles`, `IAM_permissions`, `IAM_clients` e tabelas de junção) + seed das 18 permissões do catálogo e do papel `Administrator` com todas elas — ver runbook de bootstrap em `docs/ARCHITECTURE.md` |
| `20260804174216_AddClientsProvisionPermission` | permissão `clients.provision` (autoprovisionamento de client de agente de máquina) |
| `20260908200316_AddCustomerEmployeeAcPermissions` | as 31 permissões das features novas da `CustomerEmployeeAC.Api` (`sales.*`, `services.*`, `financial_reports.view`, `it_assets.*`, `hardware_suppliers.*`, `transport_orders.*`, `technicians.*`, `technical_requests.*`, `company_customers.emit_nfse`), todas concedidas ao papel `Administrator` |
