# SkeletonApp.Api

Emite e valida os tokens do sistema, para usuários e para clients de API.

## Stack

- .NET 11, ASP.NET Core Minimal APIs
- Camadas: `Domain` / `Application` / `Infrastructure` / `Api`
- MySQL (`Microting.EntityFrameworkCore.MySql`), mediator próprio, `FluentValidation`, `BCrypt.Net-Next`,
  `Otp.NET`, `MailKit`
- `SkeletonApp.Domain.Tests` (xUnit v3)

## Configuração

O `.env` fica na raiz do sistema (modelo em `.env.example`) e é lido pela API e pelo `dotnet ef`.
Em HOM e PRO, use variáveis de ambiente reais.

| Variável | Para quê |
|---|---|
| `DATABASE_ENVIRONMENT` | `DEV`, `HOM` ou `PRO`. Obrigatória: sem ela a API não sobe |
| `SKELETON-APP-DEV` / `-HOM` / `-PRO` | Connection string de cada ambiente; preencha só a do próprio |
| `Authentication__Jwt__SecretKey` | Assinatura dos tokens, 32 caracteres ou mais |
| `Encryption__Key` | 32 bytes em base64; cifra o segredo do 2FA. Perdeu a chave, perdeu o 2FA |
| `App__PublicUrl` | Endereço das telas, usado nos links dos e-mails |
| `Email__*` | SMTP. `UseSsl=false` só em desenvolvimento |

CORS: só as origens de `Cors:AllowedOrigins`. Sem nenhuma, nada é liberado.

## Build, testes e execução fora do Docker

```powershell
dotnet build SkeletonApp.sln
dotnet test SkeletonApp.sln
dotnet watch run --project SkeletonApp.Api     # http://localhost:5240, documentação em /scalar/v1
```

O banco e o Mailpit podem vir do compose: `docker compose --profile dev up -d db mail`.

## Migrations

```powershell
dotnet tool restore          # uma vez: instala o dotnet-ef do projeto
dotnet ef migrations add <Nome> --project SkeletonApp.Infrastructure --startup-project SkeletonApp.Api `
  --output-dir SharedContext/Data/Migrations
dotnet ef database update --project SkeletonApp.Infrastructure --startup-project SkeletonApp.Api
```

A API não aplica migration ao subir. O `database update` usa o banco de `DATABASE_ENVIRONMENT`:
confira a variável antes de rodar. A versão do servidor usada pelo `dotnet ef` é a 9.7.4, ou a de
`MYSQL_SERVER_VERSION`.
