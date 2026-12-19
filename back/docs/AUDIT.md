# Auditoria de arquitetura e segurança — 2026-07-24

Revisão completa de `D:\Projects\skeleton-app\back` (183 arquivos C#, ~5000 linhas): Domain,
Application, Infrastructure e Api. O objetivo foi avaliar a arquitetura, corrigir o que
precisasse de ajuste e documentar o resultado. Este arquivo é o registro dessa revisão —
consulte `ARCHITECTURE.md` para a documentação viva do sistema.

## Contexto encontrado

O repositório não tinha controle de versão (`git init` foi o primeiro passo, para que todas
as mudanças abaixo fiquem revisáveis como diff a partir de um commit-baseline com o estado
anterior). A base de código em si é uma implementação DDD/Clean Architecture bem estruturada
— separação de camadas consistente, Result pattern, mediator próprio, validação via
FluentValidation, domain events, e um catálogo de permissões já bem pensado. Os problemas
encontrados foram pontuais, não estruturais.

## Corrigido

### Crítico

- **Connection string do MySQL só lia uma variável de ambiente.**
  `SkeletonApp.Infrastructure/DependencyInjection.cs` registrava o `DbContext` lendo apenas
  `dev-skeleton-app-cs`, ignorando `prod-skeleton-app-cs`/`homo-skeleton-app-cs` — apesar de
  `DesignTimeDbContextFactory` (usado pelo `dotnet ef`) já checar as três variáveis
  corretamente. Resultado: a aplicação subiria com connection string vazia em homologação e
  produção. Havia inclusive uma segunda implementação da mesma lógica
  (`AppExtensions.SetConnectionString` + `AppSettings.ConnectionStringValue`), mas ela nunca
  era lida por ninguém — dead code que mascarava o bug. Corrigido para usar a mesma ordem de
  prioridade do factory (`prod > dev > homo`); o dead code foi removido.

- **Gap de autorização documentado no próprio `ARCHITECTURE.md` e nunca fechado.** Os 6
  endpoints administrativos (`lock`/`unlock` de usuário, criar role, atribuir/remover role,
  criar client) usavam `.RequireAuthorization()` genérico — qualquer usuário autenticado podia
  bloquear outros usuários ou emitir credenciais de máquina. Adicionada a permissão
  `identity.admin` (`PermissionsConst.Identity.Admin`), uma policy `IdentityAdmin`
  (`SkeletonApp.Api/Authorization/AuthorizationPolicyConst.cs`) que exige essa claim, e os 6
  endpoints agora usam `.RequireAuthorization(AuthorizationPolicyConst.IdentityAdmin)`. Um
  papel `Administrator` com todas as permissões do catálogo foi semeado via migration
  (`AddIdentityAdminRole`) para servir de base ao bootstrap manual do primeiro admin —
  runbook em `ARCHITECTURE.md`.

### Estrutural

- **Pasta de migrations do EF Core corrompida.** Os únicos arquivos de migration existiam em
  `SkeletonApp.Infrastructure/back/SkeletonApp.Infrastructure/Migrations/` e
  `SkeletonApp.Infrastructure/back/SkeletonApp/Infrastructure/Migrations/` — evidência de que
  `dotnet ef migrations add` foi rodado a partir do diretório errado (`D:\Projects\skeleton-app`
  em vez de `D:\Projects\skeleton-app\back`), e o namespace gerado
  (`SkeletonApp.Infrastructure.back.SkeletonApp.Infrastructure.Migrations`) refletia esse erro.
  Não havia pasta `Migrations/` de verdade. Arquivos movidos para
  `SkeletonApp.Infrastructure/Migrations/`, namespace corrigido para `SkeletonApp.Infrastructure.Migrations`,
  pasta `back/` removida. (O `README.md` também documentava 3 migrations que não existiam
  fisicamente — corrigido para refletir a migration única que de fato existia.)

- **CORS estava morto (comentado) e nunca foi ligado.** `AppExtensions.cs` tinha um bloco
  `AddCrossOrigin` inteiro comentado, e `Program.cs` nunca chamava `UseCors`. Como o
  `ARCHITECTURE.md` documenta um Frontend Angular como consumidor direto (cross-origin) desta
  API, isso teria impedido o frontend de funcionar fora de um proxy reverso. Implementado como
  `AppExtensions.AddCrossOrigin`, config-driven via `Cors:AllowedOrigins` (nunca
  `AllowAnyOrigin` — sem origens configuradas, nenhuma é liberada).

### Limpeza (dead code)

- `SkeletonApp.Application/SharedContext/Configurations/AppSettings.cs` — estado estático mutável
  para connection string que nada lia (ver bug crítico acima). Removido.
- `SkeletonApp.Application/SharedContext/Configurations/JwtSettings.cs` — arquivo inteiro
  comentado, com `namespace CustomerEmployeeAC.Api.Configurations` — conteúdo de outro
  repositório colado no lugar errado. Removido.
- `AppExtensions.ExceptionHandler(this IApplicationBuilder)` e `ExceptionWrapper` — método
  nunca chamado (o pipeline real usa `ExceptionMiddleware`), e que devolveria stack trace bruto
  ao cliente se algum dia fosse ligado por engano. Removidos.

### Consistência de API

- `ExceptionMiddleware` mapeava boa parte das domain exceptions para `400 Bad Request`
  genérico por não ter um `case` próprio (`ClientNotFoundException`, `RoleNotFoundException`,
  `PermissionNotFoundException`, `EmailNotConfirmedException`, etc. caíam no fallback
  `DomainException => 400`). Adicionados os `case`s faltantes com o status HTTP correto
  (404 para *NotFound, 409 para *AlreadyExists, 403 para *Inactive/EmailNotConfirmed, 401
  para InvalidClientCredentials).

### Cobertura de testes

- Não havia nenhum projeto de teste no repositório. Adicionado `SkeletonApp.Domain.Tests`
  (xUnit) cobrindo as regras de negócio do domínio — `Email` (validação/normalização),
  `User` (lockout, login, confirmação de e-mail, reset de senha, 2FA, papéis) e `Role`/`Client`
  (concessão de permissões, ativação). 29 testes, todos passando.

## Verificado, sem alteração de código

- A migration `AddIdentityAdminRole` foi escrita manualmente (não gerada via `dotnet ef
  migrations add`) porque este ambiente não tem um MySQL acessível — `ServerVersion.AutoDetect`
  exige uma conexão de verdade para o tooling do EF funcionar. Para compensar, os GUIDs
  determinísticos foram calculados com o mesmo algoritmo de `PermissionSeed`, e a migration foi
  validada construindo o `AppDbContext` com uma `MySqlServerVersion` fixa (sem rede) num
  harness descartável: o modelo compilou, e `IMigrator.GenerateScript()` produziu o SQL
  esperado (INSERTs corretos para a permissão, o papel e os 18 vínculos `role_permissions`).
  Isso não substitui rodar `dotnet ef database update` de verdade contra um MySQL antes do
  primeiro deploy.
- `ServerVersion.AutoDetect(connectionString)` em `DependencyInjection.cs` e
  `DesignTimeDbContextFactory.cs` faz uma consulta de rede a cada início da aplicação. É um
  padrão comum, não um bug, mas fixar a versão do servidor (`new MySqlServerVersion(...)`)
  eliminaria essa latência/dependência de rede no boot — não alterado aqui por não saber a
  versão real do MySQL de produção.
- Diferença de timing entre "usuário não existe" e "senha errada" no login (`Login/Handler.cs`
  lança direto se o e-mail não existe, sem computar hash) — teoricamente detectável por timing
  attack, mas de risco baixo aqui porque não há enumeração de e-mails por outro canal já
  bloqueada; não alterado para não introduzir complexidade sem um requisito de negócio que a
  justifique.
- Inconsistência menor entre validators de e-mail (`Register` usa `Matches(UserConst.Email.Pattern)`,
  `RequestPasswordReset` usa `.EmailAddress()` do FluentValidation) — ambos funcionam
  corretamente, não unificado para não gerar diff sem valor.

## Como isso foi validado

- `dotnet build SkeletonApp.sln` — 0 erros, 0 avisos.
- `dotnet test SkeletonApp.Domain.Tests` — 29/29 testes passando.
- Migration validada via harness descartável (model build + geração de script SQL), descrito
  acima.
