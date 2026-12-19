# SPEC — Transformar o Credence em esqueleto genérico (`SkeletonApp`)

| | |
|---|---|
| **Para** | o dev que vai aplicar: uma sessão do Claude Code com o modelo Sonnet |
| **Data** | 2026-12-19 |
| **Ponto de partida** | branch `feat/gestao-de-identidade`, commit `e6d22f5` (mais o commit que adiciona esta spec) |
| **Estado** | nada foi aplicado |

## 1. Objetivo

Este projeto é um **sistema de login básico, usado como ponto de partida de todo projeto novo**. Ele não conhece nenhum outro sistema: não cita, não depende e não guarda nada de projeto algum. Hoje ainda não é assim, porque carrega marca, contatos, servidor e permissões de outros trabalhos. No fim desta spec, todo sistema novo nasce dele com um comando:

```powershell
dotnet new skeleton-app -n OrderDesk --title "Central de Pedidos"
```

O que o molde entrega pronto: cadastro, login, confirmação de e-mail, recuperação de senha, 2FA (TOTP), bloqueio por tentativas, perfil, e administração de usuários, papéis, permissões e clients de API.

### Regras para quem executa

Você não participou do estudo que gerou esta spec. Tudo o que precisa está aqui e no `CLAUDE.md`. Leia os dois **inteiros** antes de mudar qualquer arquivo.

1. **Uma fase por vez, um commit por fase**, com a mensagem `esqueleto(fase N): <o que mudou>`. Só passe à próxima quando o "Terminou quando" da atual estiver provado com comando executado, não por leitura do código.
2. **Se a sessão for interrompida**, `git log --oneline` mostra a última fase concluída. Continue da seguinte.
3. **Se a realidade divergir da spec:** diferença mecânica (linha deslocada, um arquivo a mais com o mesmo problema), resolva e anote no relatório. Diferença que muda uma decisão da seção 2, **pare e pergunte ao dono**.
4. **Teste que falha não se apaga nem se afrouxa.** Só mude um teste quando a spec mudou a regra que ele confere.
5. **Código Angular** passa pela skill `angular-developer` (regra 8 do `CLAUDE.md`).
6. **Biblioteca compartilhada** citada nas fases: `Y:/nsti/tecnica/manager/operations/dev/ai.library/`. Copie de lá, mantendo a origem no cabeçalho; não reescreva.
7. **Não faça os itens da seção 13.** Viu outro problema? Vai para o relatório, não para o código.
8. **O que não conseguir conferir** (por exemplo, a aparência das telas, se não houver navegador), diga que não conferiu.

**Só com autorização expressa do dono:** enviar ao GitHub (`push`, tag, PR), fazer merge em `master` e apagar esta spec.

**Nunca:** mexer na pasta original em `Y:` (trabalhe no clone da Fase 0); abrir ou mostrar o `back/.env` de lá; rodar migration em HOM ou PRO; apagar a pasta de backup do Git; parar containers que você não criou.

### Como ler esta spec

Cada fase tem **o porquê**, **o que fazer** e **como saber que terminou**. Faça as fases na ordem e um commit por fase. A ordem importa: a renomeação mexe em 415 arquivos e, se vier antes, esconde no diff as mudanças que precisam de revisão.

Um critério resolve quase toda dúvida que aparecer no caminho:

> **Se eu criasse amanhã um sistema de outra empresa, eu teria que apagar isto?** Se sim, não pertence ao esqueleto.

### O que o projeto novo absorve

O esqueleto é neutro, e o projeto novo lhe dá as próprias características. Para isso não virar uma caça a arquivos, cada característica tem **um ponto de entrada**:

| Característica | Onde o projeto novo define | Como |
|---|---|---|
| **Nomes** (sistema, projetos C#, banco, containers, token) | Comando `dotnet new` | `-n` e `--title` preenchem tudo na criação |
| **Frase de apoio** | `front/src/app/core/config/app-identity.constants.ts` | Editar `tagline` |
| **Identidade visual: cores e fonte** | `front/src/theme.css` | Editar os tokens; todas as telas acompanham |
| **Identidade visual: logo e favicon** | `front/public/branding/` | Trocar os dois arquivos, com os mesmos nomes |
| **Permissões: quais existem** | `back/<Projeto>.Domain/SharedContext/Permissions/SystemPermissionsConst.cs` | Acrescentar os códigos; a tela de papéis passa a mostrá-los |
| **Permissões: no front** | `front/src/app/core/config/system-permissions.constants.ts` | Espelhar os códigos usados nas rotas |

O `UserContext` (back) e as pastas `auth/`, `account/` e `admin/` (front) são o login. **O projeto novo não edita essas pastas.** Se precisar editar, falta um ponto de entrada no esqueleto, e é nele que se corrige.

## 2. Decisões

| # | Decisão | Motivo |
|---|---|---|
| D1 | "Tirar telefone e e-mail" = tirar os **dados de contato** da empresa. O e-mail como **credencial de login fica**. | O único telefone do projeto está no rodapé, ao lado do e-mail de contato. Já o e-mail do usuário sustenta login, confirmação e recuperação de senha. |
| D2 | O trabalho é feito **neste mesmo repositório**. O esqueleto substitui o Credence: branch própria, PR e merge em `master` depois do aceite. A tag `credence-v1` guarda o estado anterior. | O dono confirmou que nenhum sistema no ar usa os tokens do Credence. A tag custa nada e permite voltar atrás. |
| D3 | O nome-molde é `SkeletonApp` / `skeleton-app` / `SKELETON-APP`. | Precisa ser uma palavra que não apareça em mais nada, porque será trocada por busca em todos os arquivos. `BaseApp`, por exemplo, casaria com `database-app`. |
| D4 | Sistemas novos são criados com `dotnet new`, recurso do próprio SDK. | Troca nome de arquivo, pasta e conteúdo, sem script nosso para manter. |
| D5 | O `Client` (credencial de API, máquina a máquina) fica. O **autoprovisionamento** sai. | O primeiro serve a qualquer sistema. O segundo foi feito para o instalador de um sistema específico. |
| D6 | A home de marketing sai; `/` leva ao painel e, sem sessão, ao login. | É texto de venda de um produto. Todo sistema novo teria que apagá-la. |
| D7 | As 3 migrations viram uma só, `InitialCreate`. | As atuais contam a história de outro sistema e semeiam 50 permissões, quase todas dele. |
| D8 | Permissões do projeto ficam em arquivo próprio, separado das do login. | O projeto novo acrescenta as dele sem tocar no login, e uma correção feita no login do esqueleto pode ser levada aos projetos sem conflito. |
| D9 | **Nenhuma citação a outro sistema**, nem em comentário, exemplo, teste ou documento. No fim, até esta spec é apagada. | Uma citação esquecida se multiplica em cada projeto criado. |

## 3. Fase 0 — Preparação (não pule)

**Por quê.** Há um risco real aqui. O código escolhe o banco pela ordem `prod-credence-cs` > `dev-credence-cs` > `homo-credence-cs`, e o `back/.env` desta pasta define a chave de *prod*, que segundo o `back/README.md` aponta para **homologação**. Um `dotnet ef database update` distraído iria para lá.

1. Trabalhe num clone em disco local, no Git Bash. A pasta original fica num compartilhamento de rede: é lenta, e o Git a recusa com "dubious ownership". As três variáveis liberam só esta sessão do terminal, sem mudar a configuração da máquina:

   ```bash
   export GIT_CONFIG_COUNT=1 GIT_CONFIG_KEY_0=safe.directory GIT_CONFIG_VALUE_0='*'
   git clone -b feat/gestao-de-identidade \
     'file:////claude-01/net$/nsti/tecnica/projects/interno/credence' /c/dev/credence-esqueleto
   cd /c/dev/credence-esqueleto
   ```

   O clone vem sem o `.env` antigo. É assim que deve ficar: **não o copie**.
2. Marque o estado atual e crie a branch, só localmente:

   ```bash
   git tag credence-v1 e6d22f5
   git switch -c feat/esqueleto-generico
   ```

3. Rode `npm ci` em `front/`.
4. Confirme a linha de base. Estes números foram medidos em 2026-12-19:

   | Comando | Esperado |
   |---|---|
   | `dotnet test` (em `back/`) | 57 aprovados |
   | `npx ng test --watch=false` (em `front/`) | 91 aprovados, 29 arquivos |
   | `npx ng build` (em `front/`) | sem erro |

**Regra até o fim da spec:** nenhuma migration deste trabalho roda em banco existente. Só em banco vazio.

## 4. Fase 1 — Marca e contatos

**Por quê.** O nome da empresa está digitado em mais de dez lugares. O objetivo não é apenas apagar: é fazer com que o nome do sistema exista em **um lugar por camada**.

### 4.1 Remover

| Onde | O que sai |
|---|---|
| `front/src/app/core/layout/footer/footer.component.ts` | As colunas **Contato** (telefone, e-mail, site) e **Empresa**, inteiras. Não deixe campo opcional de contato: campo vazio vira pendência em todo sistema novo. |
| `front/src/app/marketing/` | A pasta inteira |
| `front/public/branding/` | Todos os arquivos (seis dos nove nem são usados) |
| `back/Credence.Api/appsettings.json` | Servidor SMTP, remetente e usuário da empresa |
| `back/Dockerfile` | O comentário com usuário e host do servidor |

### 4.2 Fonte única do nome

**Front** — crie `front/src/app/core/config/app-identity.constants.ts`:

```ts
/** System identity. The only place in the front-end code that knows the system name. */
export const APP_IDENTITY = {
  name: 'Nome do Sistema',
  tagline: 'Acesso seguro',
} as const;

/** Prefix of every browser storage key, so two systems on the same domain never collide. */
export const STORAGE_PREFIX = 'skeleton-app';
```

Troque pelo `APP_IDENTITY` (ou texto neutro) em:

- `header.constants.ts` (`home`)
- `logo.constants.ts`
- `footer.component.ts` (a linha de copyright)
- `login.page.html` (subtítulo)
- `dashboard.page.html` (boas-vindas)

As chaves de armazenamento usam o prefixo: `nsti.theme` em `theme.constants.ts` e `credence.refreshToken` em `auth.facade.ts` e no seu spec.

`index.html` não importa TypeScript. Escreva ali `<title>Nome do Sistema</title>` e uma `description` neutra; o `dotnet new` troca o texto.

**Back** — crie `AppIdentitySettings` (seção `App`, com `Name` e `PublicUrl`) na Application, ao lado dos outros `*Settings`:

```json
"App": { "Name": "Nome do Sistema", "PublicUrl": "http://localhost:5371" }
```

Use `App:Name` nestes pontos, hoje fixos em "Credence":

- título do Scalar (`AppExtensions.cs`)
- título do OpenAPI (`DocumentationExtension.cs`)
- emissor do 2FA (`SetupTwoFactor/Handler.cs`), que é o nome mostrado no aplicativo autenticador
- assunto do e-mail de boas-vindas (`EmailServiceConst.cs`)

### 4.3 Rotas

Em `app.routes.ts`, a rota vazia passa a ser `{ path: '', pathMatch: 'full', redirectTo: 'account' }`. O `authGuard` já manda para o login quem não tem sessão, então os links para `/` no cabeçalho e no logout continuam corretos.

### 4.4 Logo e cores neutras

- `LogoComponent`: o símbolo vira `branding/logo-mark.svg`, e o nome sai sempre em **texto**. A variante `lockup` já tem essa versão em texto para o alto contraste; ela passa a ser a única. Favicon: `branding/favicon.svg`, com o mesmo desenho.

  ```svg
  <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24">
    <rect width="24" height="24" rx="6" fill="#1d4ed8"/>
    <path d="M12 4 18 6.5V11c0 4-2.5 7-6 8.5C8.5 18 6 15 6 11V6.5Z M9 11.5 11 13.5 15 9.5"
          fill="none" stroke="#fff" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/>
  </svg>
  ```

- **Separe a identidade visual da estrutura.** Crie `front/src/theme.css` e mova para ele, de `styles.css`, os três blocos de tokens: `@theme`, modo escuro e alto contraste. Em `styles.css` ficam só as regras estruturais, e o topo passa a ser:

  ```css
  @import 'tailwindcss';
  @import './theme.css';
  ```

  Assim o projeto novo troca um arquivo e não encosta no resto. Dois valores estão duplicados fora dali e devem sair: a `<meta name="theme-color">` do `index.html` e a tabela de cores do `DESIGN_SYSTEM.md`, que passa a apontar para `theme.css`.

- Em `theme.css`, troque **somente estes tokens** e escreva comentários novos, sem história de marca. Todo o resto herda.

  | Token | Claro | Escuro (sistema) | Alto contraste |
  |---|---|---|---|
  | `--color-primary` | `#1d4ed8` | `#60a5fa` | `#0000cc` |
  | `--color-primary-hover` | `#1e40af` | `#93c5fd` | `#000099` |
  | `--color-on-primary` (**novo**) | `#ffffff` | `#0f172a` | `#ffffff` |
  | `--color-accent` / `-hover` | `#60a5fa` / `#93c5fd` | (igual) | `#0000cc` / `#000099` |
  | `--color-ink` / `-soft` / `-raised` / `-border` | `#0f172a` / `#1e293b` / `#334155` / `#475569` | (igual) | não muda |
  | `--color-ink-text` / `-muted` | `#f1f5f9` / `#94a3b8` | (igual) | não muda |
  | `--color-particle` / `-link` | `#cbd5e1` / `#60a5fa` | (igual) | não muda |

- Troque `text-white` por `text-on-primary` em todo elemento com fundo `bg-primary` (`grep -rn "text-white" front/src`). **Isto corrige um defeito atual:** no modo escuro, o texto branco dos botões tem contraste de 1,99:1, e o mínimo AA é 4,5:1. Com os valores acima, o pior caso dos botões é 6,70:1.

**Terminou quando** o login, o painel e o rodapé não mostram nenhuma empresa, nos três temas, e trocar `--color-primary` em `theme.css` muda os botões de todas as telas.

## 5. Fase 2 — Permissões: tirar as alheias, abrir lugar para as do projeto

**Por quê.** O catálogo tem 50 permissões, e 48 são de outro sistema (funcionários, vendas, corridas, notas fiscais…). Num projeto novo elas apareceriam na tela de papéis como opções que não controlam nada. O certo é o contrário: o esqueleto traz só a permissão do próprio login, e o projeto acrescenta as suas.

### 5.1 Remover

1. `PermissionsConst.cs`: mantenha `CodeGroupSeparator`, `Identity.Admin` e a lista `All`. Remova as outras classes, `Clients` e `ProvisionableByMachine`.
2. Remova o autoprovisionamento de ponta a ponta:
   - `UseCases/ProvisionClient/`
   - `ProvisioningEndpoints.cs` e `ProvisioningEndpointConst.cs`
   - `PermissionNotAllowedForProvisioningException.cs`, sua mensagem em `UserExceptionsConst.cs` e sua linha em `ExceptionMiddleware.cs`
   - o `MapProvisioningEndpoints` e a policy `ClientsProvision` em `Program.cs`
3. Nos testes, troque os códigos de negócio por códigos neutros (`sample.view`, `sample.edit`, `other.view`), como constantes do próprio teste. Arquivos: `UserManagementTests.cs`, `RoleAndClientManagementTests.cs`, `RoleAndClientTests.cs` e, no front, `role-and-client-management.use-case.spec.ts`. **Não apague teste**: a regra testada continua valendo, só o exemplo muda.
4. Reescreva os comentários que citam outros sistemas, produtos ou modelos prontos. Não basta tirar o nome: o comentário precisa fazer sentido sozinho. Estão em:
   - back: `Client.cs`, `ClientName.cs`, `JwtClaimTypesConst.cs`, `AuthorizationPolicyConst.cs`, `DesignTimeDbContextFactory.cs`, `ListPermissions/Response.cs`
   - front: `auth-card.component.ts`, `permission-picker.component.ts`, `particle-field.component.ts`, `particle-field.constants.ts`, `styles.css`

### 5.2 Abrir o lugar das permissões do projeto

1. Crie `Domain/SharedContext/Permissions/SystemPermissionsConst.cs`. No esqueleto ela é **vazia de propósito**:

   ```csharp
   /// <summary>
   /// Permissions of the system built on top of this base. Empty in the base itself:
   /// each new project declares its own codes here and never edits the login permissions.
   /// </summary>
   public static class SystemPermissionsConst
   {
       // public static class Orders
       // {
       //     public const string View = "orders.view";
       // }

       public static IReadOnlyList<(string Code, string Description)> All { get; } =
       [
           // (Orders.View, "Visualizar pedidos"),
       ];
   }
   ```

2. Em `PermissionsConst`, junte as duas listas. O seed e o papel `Administrator` já leem `All`, então recebem as novas sem mudança:

   ```csharp
   public static IReadOnlyList<(string Code, string Description)> All { get; } =
   [
       (Identity.Admin, "Administrar usuários, papéis e clients"),
       .. SystemPermissionsConst.All,
   ];
   ```

3. Em `Program.cs`, registre uma policy por permissão, com o próprio código como nome. Depois apague `AuthorizationPolicyConst` e use `PermissionsConst.Identity.Admin` nos endpoints de administração:

   ```csharp
   var authorization = builder.Services.AddAuthorizationBuilder();

   foreach (var (code, _) in PermissionsConst.All)
       authorization.AddPolicy(code, policy => policy.RequireClaim(JwtClaimTypesConst.Permission, code));
   ```

   Proteger um endpoint do projeto passa a ser uma linha: `.RequireAuthorization(SystemPermissionsConst.Orders.View)`.

4. No front, crie `core/config/system-permissions.constants.ts` (vazio, com o comentário de que espelha o arquivo do back), acrescente `hasPermission(code)` ao `AuthFacade` e crie `core/guards/permission.guard.ts`. O `adminGuard` passa a ser `permissionGuard(IDENTITY_ADMIN_PERMISSION)`:

   ```ts
   /** Requires an active session and the given permission code. */
   export const permissionGuard = (permission: string): CanActivateFn => () => {
     const authFacade = inject(AuthFacade);
     const router = inject(Router);

     if (!authFacade.isAuthenticated()) return router.createUrlTree(['/auth/login']);

     return authFacade.hasPermission(permission) || router.createUrlTree(['/account']);
   };
   ```

   A tela de papéis não muda: ela lê o catálogo da API e agrupa pelo prefixo do código.

> O guard do front só melhora a navegação. Quem protege de verdade é a policy do back.

Ainda **não** mexa nas migrations; elas são da Fase 6.

**Terminou quando** os testes antigos continuam passando, há teste do `permissionGuard` (sem sessão, sem a permissão e com ela), e `git grep -nE "Employees|Machines|AggregateApps|Provision" -- "back/*.cs" ":!*Migrations*"` não retorna nada.

## 6. Fase 3 — Configuração e ambientes

### 6.1 Escolha explícita do banco

**Por quê.** Com a ordem `prod > dev > homo`, a *presença* de uma variável decide o banco. É a armadilha da Fase 0, e contraria a regra 7.2 do `CLAUDE.md`: escolha manual, nunca inferida.

1. Copie `csharp/db/ConnectionStringSelector.cs` da biblioteca compartilhada (`dev/ai.library`) para a Infrastructure, com o cabeçalho `Source:`. Não reescreva: ele já faz exatamente isto.
2. Em `Program.cs`, antes de `AddInfrastructure`:

   ```csharp
   var databaseEnvironment = builder.Configuration[DatabaseConst.EnvironmentVariable]   // "DATABASE_ENVIRONMENT"
       ?? throw new InvalidOperationException(DatabaseConst.EnvironmentMissingMessage);

   builder.UseConnectionString(DatabaseConst.AppName, databaseEnvironment, DatabaseConst.ConfigurationKey);
   ```

   `AppName` é `"SKELETON-APP"` e `ConfigurationKey` é `"ConnectionStrings:Default"`. Sem a variável, o sistema **não sobe**. É proposital: errar alto é melhor do que conectar no banco errado em silêncio.
3. `AddInfrastructure` passa a ler `configuration.GetConnectionString("Default")`. Apague `ResolveConnectionString` e o `DebugConnectionString` comentado.
4. `DesignTimeDbContextFactory` usa `ConnectionStringSelector.Resolve` quando `DATABASE_ENVIRONMENT` existir; sem ela, a string fictícia atual. Troque `credence__server__version` por `MYSQL_SERVER_VERSION`.
5. No front, copie `typescript/config/use-connection-string.ts` da biblioteca. Chame `connection.useConnectionString('DEV')` em `main.ts` e faça o `API_BASE_URL` ler `connection.active()`. Divida o proxy em `proxy.dev.conf.json`, `proxy.hom.conf.json` e `proxy.prod.conf.json`.

### 6.2 Um compose só, na raiz

Apague `back/docker-compose-homo.yaml`, `back/docker-compose-local.yaml` e `back/docker-composeyaml.old`. Crie `docker-compose.yml` na raiz:

```yaml
name: skeleton-app

services:
  db:
    image: mysql:8.0
    restart: unless-stopped
    environment:
      MYSQL_ROOT_PASSWORD: ${MYSQL_ROOT_PASSWORD:?defina no .env}
      MYSQL_DATABASE: ${MYSQL_DATABASE:?defina no .env}
      MYSQL_USER: ${MYSQL_USER:?defina no .env}
      MYSQL_PASSWORD: ${MYSQL_PASSWORD:?defina no .env}
    ports:
      - "127.0.0.1:${DB_PORT:-3308}:3306"
    volumes:
      - db-data:/var/lib/mysql
    healthcheck:
      test: ["CMD-SHELL", "mysqladmin ping -h 127.0.0.1 -u root -p$$MYSQL_ROOT_PASSWORD"]
      interval: 5s
      timeout: 5s
      retries: 30
      start_period: 20s

  # Caixa de e-mail de mentira: tudo que o sistema envia aparece em http://localhost:8025
  mail:
    image: axllent/mailpit:v1.27
    profiles: ["dev"]
    ports:
      - "127.0.0.1:${MAIL_UI_PORT:-8025}:8025"
      - "127.0.0.1:${MAIL_SMTP_PORT:-1025}:1025"

  api:
    build: ./back
    restart: unless-stopped
    depends_on:
      db:
        condition: service_healthy
    env_file: [.env]
    environment:
      ASPNETCORE_ENVIRONMENT: ${ASPNETCORE_ENVIRONMENT:-Production}
      DATABASE_ENVIRONMENT: ${DATABASE_ENVIRONMENT:?DEV, HOM ou PRO}
      SKELETON-APP-DEV: "Server=db;Port=3306;Database=${MYSQL_DATABASE};User=${MYSQL_USER};Password=${MYSQL_PASSWORD}"
      Email__SmtpHost: ${CONTAINER_SMTP_HOST:-mail}
    ports:
      - "${API_PORT:-5370}:80"

  front:
    build: ./front
    restart: unless-stopped
    depends_on: [api]
    ports:
      - "${FRONT_PORT:-5371}:80"

volumes:
  db-data:
```

Quatro pontos que merecem atenção:

- **Nunca escreva `${SKELETON-APP-DEV}` no compose.** O hífen é o operador de valor padrão: o Docker lê "variável `SKELETON`, padrão `APP-DEV`" e injeta o texto `APP-DEV` como connection string, sem erro. Por isso as strings HOM e PRO chegam por `env_file`.
- O `.env` de cada servidor preenche **só** a string do próprio ambiente.
- Não há `container_name` fixo, e as portas vêm do `.env`. Com isso, dois sistemas nascidos do molde rodam na mesma máquina.
- O Mailpit permite confirmar o e-mail e entrar no primeiro dia, sem SMTP real.

Em `front/nginx.conf`, os dois `proxy_pass` passam a `http://api:80`.

### 6.3 `.env.example` na raiz

Mova `back/.env.example` para a raiz (o `DotNetEnv` procura nas pastas acima, então `dotnet watch run` continua achando o `.env`). Inclua `.env` no `.gitignore` da raiz.

```dotenv
# DEV, HOM ou PRO. Obrigatória: o sistema não sobe sem ela.
DATABASE_ENVIRONMENT=DEV

SKELETON-APP-DEV=Server=localhost;Port=3308;Database=app;User=app;Password=troque-me
SKELETON-APP-HOM=
SKELETON-APP-PRO=

MYSQL_ROOT_PASSWORD=troque-me
MYSQL_DATABASE=app
MYSQL_USER=app
MYSQL_PASSWORD=troque-me

# Mínimo de 32 caracteres. Uma chave DIFERENTE por sistema e por ambiente.
Authentication__Jwt__SecretKey=

# 32 bytes em base64 (openssl rand -base64 32). Perdeu a chave, perdeu o 2FA dos usuários.
Encryption__Key=

App__PublicUrl=http://localhost:5371

# Mailpit (desenvolvimento). Em HOM/PRO: SMTP real, UseSsl=true e CONTAINER_SMTP_HOST igual ao SmtpHost.
Email__SmtpHost=localhost
Email__SmtpPort=1025
Email__SenderEmail=noreply@example.com
Email__SenderName=Nome do Sistema
Email__Username=
Email__Password=
Email__UseSsl=false
```

### 6.4 Defeitos de configuração a corrigir junto

| Defeito | Onde | Correção |
|---|---|---|
| CORS aberto: `"AllowedOrigins": ["*"]` libera qualquer origem fora de Development, o contrário do que o README afirma | `appsettings.json` | Lista vazia `[]` |
| `"UseSsl": false` envia usuário e senha do SMTP sem criptografia | `appsettings.json` | `true`; só o `.env` de DEV desliga |
| Falta `back/.dockerignore`: o `COPY . .` leva `.env`, `bin/` e `obj/` para a imagem de build | `back/` | Criar com `.env`, `**/bin`, `**/obj`, `.git*`, `docs` |
| O `.http` chama `/weatherforecast`, rota que não existe | `Credence.Api.http` | Chamar `/health` |

### 6.5 E-mails que funcionam

**Por quê.** O e-mail manda só o token em texto, mas as telas do front esperam `?token=` na URL. O usuário teria que montar o link à mão. Num esqueleto de login, isso precisa vir funcionando.

Em `EmailService.cs` e `EmailServiceConst.cs`:

1. Coloque o link completo: `{App:PublicUrl}/auth/confirm-email?token={token}` e `{App:PublicUrl}/auth/reset-password?token={token}`.
2. Leia os prazos de `EmailConfirmationSettings` e `PasswordResetSettings`. Os "60 minutos" e "30 minutos" estão digitados no texto e mentem se a configuração mudar.
3. Passe o nome do usuário por `WebUtility.HtmlEncode`. Hoje o nome vai cru para o HTML, e o cadastro é público: um estranho pode cadastrar o e-mail de uma vítima com um link no lugar do nome, e **o seu servidor** envia o golpe.

**Para testar nesta máquina**, crie o `.env` do clone com senhas novas, geradas na hora (`openssl rand -hex 24`). As portas 3308, 5370 e 5371 podem estar ocupadas pelo Credence atual: nesse caso mude `DB_PORT`, `API_PORT` e `FRONT_PORT` no `.env`, acertando junto a porta dentro de `SKELETON-APP-DEV` e de `App__PublicUrl`. Não pare os containers dele.

**Terminou quando**, partindo de `cp .env.example .env` com as chaves preenchidas, `docker compose --profile dev up -d --build` sobe os quatro serviços e o `/health` responde. O fluxo completo é conferido na Fase 6, com o banco novo.

## 7. Fase 4 — Segurança do que fica gravado

**Por quê agora.** Um defeito num produto é um defeito. Num molde, ele nasce de novo em cada sistema. Estes itens mudam colunas, e antes da `InitialCreate` isso não custa migração nenhuma.

1. **Tokens em texto puro no banco.** Quem ler a tabela de usuários usa o refresh token ou o token de redefinição de qualquer um. Copie `csharp/security/TokenHasher.cs` da biblioteca para `Domain/SharedContext/Security/` e grave só o hash de:
   - `RefreshToken`
   - `EmailConfirmationToken`
   - `PasswordResetToken`
   - `TwoFactorTemporaryToken`

   O `User` aplica o hash ao receber o token, e o `UserRepository` aplica ao parâmetro antes de buscar. O usuário continua recebendo o token original.
2. **Segredo do 2FA em texto puro.** Copie `EncryptedValue.cs` e `IEncryptionKeyProvider.cs` para a mesma pasta. `TwoFactorSecret` passa a `EncryptedValue?`, com `HasConversion` e coluna de 256. A chave vem de `Encryption:Key`, validada no startup como já é feito com a chave do JWT.
3. **Validade do refresh token ignorada.** `RefreshTokenExpirationDays` existe na configuração, mas três handlers usam `AddDays(7)` fixo (`Login`, `RefreshToken`, `VerifyTwoFactor`). Inclua `RefreshTokenExpiresAt` no record `JwtToken`, preenchido pelo `JwtService`, e use-o nos três.

**Por que hash num caso e cifra no outro?** Pergunte sempre: *preciso ler o valor de volta?* O token só é comparado, então hash basta, e nem quem tem o banco recupera o original. O segredo do 2FA é usado para calcular o código a cada login, então precisa ser decifrado. A regra 9 do `CLAUDE.md` trata só da cifra; registre nela a exceção dos tokens de busca, porque um valor cifrado muda a cada gravação e não pode ser pesquisado.

**Testes novos (mínimo):**

- o valor gravado é diferente do token entregue, e a confirmação com o token original funciona;
- o segredo do 2FA vai e volta pela cifra, e a chave errada falha;
- o refresh token respeita a quantidade de dias configurada.

## 8. Fase 5 — Renomear `Credence` → `SkeletonApp`

**Por quê num commit só.** É uma troca mecânica. Isolada, a revisão se resume a "o roteiro está certo e os testes passam".

Na raiz, no Git Bash, com a árvore limpa e sem `bin/` e `obj/`:

```bash
set -euo pipefail
FROM=Credence; TO=SkeletonApp

# conteúdo (-b preserva CRLF)
git grep -lzIi "$FROM" -- ':!SPEC-*.md' | xargs -0 sed -b -i \
  -e 's/CREDENCE/SKELETON-APP/g' -e 's/Credence/SkeletonApp/g' -e 's/credence/skeleton-app/g'

# pastas dos projetos
for d in back/$FROM.*/; do d=${d%/}; git mv "$d" "${d/$FROM/$TO}"; done

# arquivos
git ls-files | { grep "/$FROM[^/]*$\|^$FROM[^/]*$" || true; } | while read -r f; do
  git mv "$f" "$(dirname "$f")/$(basename "$f" | sed "s/$FROM/$TO/")"
done
```

Este roteiro foi testado num clone do commit `ce82ff3`: nenhuma ocorrência restante, build com 0 erros e 57 testes aprovados. O emissor e a audiência do JWT mudam junto, para `skeleton-app-api` e `skeleton-app-clients`.

## 9. Fase 6 — Migration única

1. Apague o conteúdo de `SharedContext/Data/Migrations/`.
2. Em `back/`:

   ```powershell
   dotnet ef migrations add InitialCreate --project SkeletonApp.Infrastructure `
     --startup-project SkeletonApp.Api --output-dir SharedContext/Data/Migrations
   ```

3. Leia o arquivo gerado. Ele deve criar só tabelas `IAM_*` e semear **1** permissão (`identity.admin`) e **1** papel (`Administrator`).
4. Com `DATABASE_ENVIRONMENT=DEV`, aplique num banco **vazio**: `dotnet ef database update --project SkeletonApp.Infrastructure --startup-project SkeletonApp.Api`.
5. Percorra o fluxo inteiro: cadastro → e-mail no Mailpit → confirmar pelo link → login → ativar 2FA → sair → entrar com 2FA → recuperar senha.

## 10. Fase 7 — O molde (`dotnet new`)

Crie `.template.config/template.json` na raiz:

```json
{
  "$schema": "http://json.schemastore.org/template",
  "author": "SkeletonApp",
  "classifications": ["Web", "Angular", "Identity"],
  "identity": "SkeletonApp.Template",
  "name": "Sistema base com login (.NET + Angular)",
  "shortName": "skeleton-app",
  "sourceName": "SkeletonApp",
  "preferNameDirectory": true,
  "tags": { "language": "C#", "type": "project" },
  "forms": {
    "kebab": { "identifier": "kebabCase" },
    "upper": { "identifier": "upperCase" },
    "upperKebab": { "identifier": "chain", "steps": ["kebab", "upper"] }
  },
  "symbols": {
    "kebabName": {
      "type": "derived", "valueSource": "name", "valueTransform": "kebab",
      "replaces": "skeleton-app", "fileRename": "skeleton-app"
    },
    "upperName": {
      "type": "derived", "valueSource": "name", "valueTransform": "upperKebab",
      "replaces": "SKELETON-APP"
    },
    "title": {
      "type": "parameter", "datatype": "string", "isRequired": true,
      "description": "Nome exibido ao usuário", "replaces": "Nome do Sistema"
    }
  },
  "sources": [{
    "modifiers": [
      {
        "exclude": [
          "**/.git/**", "**/.git.*/**", "**/.vs/**", "**/node_modules/**", "**/bin/**", "**/obj/**",
          "**/dist/**", "**/.angular/**", "**/.env", "**/*.local.json",
          ".agents/**", ".claude/**", ".template.config/**", "SPEC-*.md"
        ]
      },
      { "copyOnly": ["**/*.png", "**/*.jpg", "**/*.ico"] }
    ]
  }]
}
```

- **O `exclude` é uma barreira de segurança.** Sem `**/.env`, as suas senhas iriam para dentro de cada sistema novo.
- `.agents/` e `.claude/` da raiz ficam de fora porque todas aquelas skills já existem no perfil global. A pasta `front/.agents/` continua indo.
- O sistema gerado nasce **sem** `.git`. É o desejado: o histórico deste repositório contém o endereço e o usuário do servidor da empresa.

Essa configuração foi testada numa cópia. Um sistema `OrderDesk` saiu sem nenhuma ocorrência de `SkeletonApp`, sem o `.env`, com `ORDER-DESK-DEV` no compose e com os 57 testes passando.

## 11. Fase 8 — Documentação

| Arquivo | Ação |
|---|---|
| `back/docs/AUDIT.md` | Apagar: é o histórico do Credence, preservado na tag |
| `back/docs/ARCHITECTURE.md` | Reescrever só com o que vale para o molde: grants, claims, endpoints, travas de administração e o roteiro do primeiro administrador. Saem o catálogo antigo, os runbooks de máquina e tudo o que fala de outros sistemas |
| `back/README.md`, `front/README.md` | Reescrever. Criar `README.md` na raiz com os dois roteiros abaixo |
| `front/.ai/DESIGN_SYSTEM.md` | Tirar a história da marca; a tabela de cores passa a apontar para `theme.css` |
| `front/.ai/rules/` e `front/.ai/templates/` | Os exemplos usam `Employee`, entidade de outro sistema. Trocar por `Product`, neutro. `templates/model.md` pede reescrita, porque a regra do exemplo é sobre tempo de casa e bônus |
| `front/CLAUDE.md` | Tirar o nome do produto |
| `CLAUDE.md` | Regras 5 e 9 citam `FinancialContext`, `ITAsset` e `PasswordManagerContext`, que não existem aqui. Trocar por exemplos genéricos e apontar `EncryptedValue` para `Domain/SharedContext/Security` |

### Roteiro A — criar um sistema novo

```powershell
dotnet new install <pasta-do-esqueleto>          # uma vez por máquina; a pasta é lida ao vivo, então atualizações valem na hora
dotnet new skeleton-app -n OrderDesk --title "Central de Pedidos"
cd OrderDesk
git init
cp .env.example .env                             # preencher senhas e as duas chaves, novas
docker compose --profile dev up -d --build
cd back
dotnet ef database update --project OrderDesk.Infrastructure --startup-project OrderDesk.Api
```

Depois: cadastrar-se, confirmar o e-mail no Mailpit e promover o primeiro administrador.

```sql
INSERT IGNORE INTO IAM_user_roles (user_id, role_id)
SELECT u.id, r.id FROM IAM_users u, IAM_roles r
WHERE u.email = '<seu e-mail>' AND r.name = 'Administrator';
```

Essa promoção é manual de propósito: um endpoint público para isso seria uma porta para qualquer um virar administrador. É preciso entrar de novo em seguida, porque a permissão só vai em token novo.

Por fim, dê ao sistema as características dele, pela tabela "O que o projeto novo absorve" (seção 1): cores em `theme.css`, arte em `public/branding/`, permissões em `SystemPermissionsConst.cs`. Copie essa tabela para o `README.md` da raiz; é ela que o próximo dev vai procurar.

### Roteiro B — acrescentar a primeira funcionalidade

1. **Permissões:** os códigos em `SystemPermissionsConst` (`orders.view`, `orders.create`…) e as linhas em `All`. Espelhe no front os que protegem rotas.
2. **Domínio:** `Domain/OrderContext/`, ao lado de `UserContext`. Não misture regra de negócio no `UserContext`; ele é o login, e só.
3. **Application, Infrastructure e Api:** mesmo desenho do `UserContext` (caso de uso, repositório, mapeamento). O endpoint leva `.RequireAuthorization(SystemPermissionsConst.Orders.View)`.
4. **Migration:** uma só, com a tabela e as permissões. O papel `Administrator` recebe as novas sozinho, pelo seed.
5. **Front:** pasta `orders/` com as quatro camadas, a rota em `app.routes.ts` com `permissionGuard` e o link no cabeçalho.

## 12. Aceite

Todos precisam passar:

- [ ] **Nenhuma citação a outro sistema.** O comando abaixo não retorna nada. Os nomes aparecem nesta spec só aqui, porque a busca precisa deles:

  ```bash
  git grep -niE "credence|no ?stop|\bnsti\b|customer ?employee|employee|funcion[aá]ri|conductor|technoai|kinghost|marcus|FinancialContext|ITAsset|PasswordManager|mailto:|href=.tel:" -- ":!SPEC-*.md"
  ```

- [ ] Não há telefone no projeto, e os únicos e-mails literais usam domínios de exemplo (`example.com`, `x.com`).
- [ ] `dotnet test` com 57 testes ou mais; `npx ng test --watch=false` com 91 ou mais; `npx ng build` sem erro.
- [ ] Sem `DATABASE_ENVIRONMENT`, a API se recusa a subir e a mensagem diz qual variável falta.
- [ ] **A prova final:** seguir o Roteiro A do zero, numa pasta nova e com outro nome, e chegar ao painel como administrador **sem editar nenhum arquivo de código**. `grep -rniE "skeleton-?app|Nome do Sistema" .` na pasta gerada não retorna nada.
- [ ] **A prova da absorção:** no sistema gerado, trocar as cores, o logo e acrescentar uma permissão mexendo **só** nos arquivos da tabela da seção 1 (mais a migration da permissão). As telas mudam de cor, a permissão aparece na tela de papéis, e um endpoint protegido por ela responde 403 sem a permissão e 200 com ela.
- [ ] Dois sistemas gerados rodam ao mesmo tempo, com portas diferentes no `.env`.

### Entrega

1. Escreva o relatório: fase a fase, o que foi feito, a saída dos comandos do aceite, o que divergiu da spec e o que não foi conferido.
2. Peça ao dono a autorização para publicar.
3. Com ela: apague este arquivo num último commit (ele cita os nomes que o projeto não pode conter, e já terá cumprido o papel dele), envie a branch e a tag ao GitHub e abra o PR para `master`. O merge é do dono.

   ```bash
   git remote add github git@github.com:NoStopTi/Credence.git
   git push github credence-v1 feat/esqueleto-generico
   ```

### Pendência com o dono

A pasta `back/.git.backup-before-restructure/` está fora do Git e só existe na pasta original. **Não apague sem confirmação do dono.** Enquanto existir, ela guarda histórico antigo, e por isso está no `exclude` do molde.

## 13. Fora desta spec

Pontos vistos no estudo que não bloqueiam o molde. Cada um merece tarefa própria:

- Não há limite de requisições em login, cadastro e recuperação de senha.
- O refresh token fica no `localStorage`; o ideal é cookie `HttpOnly`.
- As classes de constantes usam `*Const`, e o `CLAUDE.md` pede `*Constants` em subpastas `*Consts`.
- O `CLAUDE.md` central pede helpers de formato brasileiro (moeda, data, fuso) que o front ainda não tem.
- Login por nome de usuário, sem e-mail: só se D1 não for o que o dono quis dizer. É outra spec, porque muda a entidade `User`, o cadastro, a recuperação de senha e a maior parte das telas.
