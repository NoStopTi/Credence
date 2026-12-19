# Arquitetura de Autenticação — SkeletonApp + CustomerEmployeeAC + Conductor

Três repositórios independentes, sem qualquer referência de projeto entre si, compõem
um único sistema de identidade e autorização:

- **SkeletonApp** (`D:\Projects\skeleton-app\back`) — este repositório. Emite os tokens.
- **CustomerEmployeeAC.Api** (`D:\Projects\customerEmployeeAC`) — API de negócio, valida os tokens.
- **Conductor.Ws** (`D:\Projects\conductor`) — serviço Windows instalado nas máquinas dos
  funcionários, consome a `CustomerEmployeeAC.Api` como cliente machine-to-machine.

```mermaid
flowchart LR
    subgraph Humano
        FE[Frontend Angular]
    end
    subgraph Maquina
        CW["Conductor.Ws (Windows Service)"]
    end
    FE -- "login e-mail/senha + 2FA" --> CR[SkeletonApp.Api]
    CW -- "client_credentials" --> CR
    CR -- "JWT HS256" --> FE
    CR -- "JWT HS256" --> CW
    FE -- "Bearer JWT" --> CE[CustomerEmployeeAC.Api]
    CW -- "Bearer JWT" --> CE
    CE -. "valida assinatura/issuer/audience<br/>com o mesmo SecretKey, sem chamada de rede" .-> CR
```

`CustomerEmployeeAC.Api` nunca chama a `SkeletonApp.Api` em tempo de requisição — ela valida o
JWT localmente (mesma `SecretKey`/`Issuer`/`Audience` configurados nos dois lados).

## Domínio (`SkeletonApp.Domain/UserContext`)

| Entidade | Papel |
|---|---|
| `User` | usuário humano — login e-mail/senha, 2FA (TOTP), lockout por tentativas, reset de senha |
| `Role` | agrupamento nomeado de `Permission`s, atribuído a `User`s (N:N) |
| `Permission` | código fixo (`employees.view`, `machines.heartbeat`, ...), seedado via migration |
| `Client` | credencial machine-to-machine (`ClientId` + hash do secret), com `Permission`s próprias (N:N) — não tem e-mail/senha |

Não existe "role de máquina": um `Client` recebe `Permission`s diretamente, sem passar por `Role`.

## Dois grants, um único emissor

### 1. Resource Owner (usuário humano) — fluxo pré-existente

`POST /v1/auth/login` — e-mail/senha (+ código 2FA se ativo) → `access_token` (60 min,
configurável) + `refresh_token` (7 dias).

Claims emitidas: `sub` (UserId), `email`, `name`, `role` (uma por `Role` atribuída), `permission`
(uma por `Permission` de todas as `Role`s do usuário, sem duplicar).

### 2. Client Credentials (máquina) — introduzido nesta fase

`POST /v1/auth/token`:

```json
{ "grantType": "client_credentials", "clientId": "...", "clientSecret": "..." }
```

→ `access_token` (15 min, sem refresh token — o cliente simplesmente solicita outro quando expira).

Claims emitidas: `sub` (ClientId), `client_name`, `permission` (uma por `Permission` do `Client`).
Sem `role`, sem `email`.

Os dois tipos de token são indistinguíveis para quem só olha a claim `permission` — é isso que
permite à `CustomerEmployeeAC.Api` usar a mesma infraestrutura de `[Authorize(Policy=...)]`
para usuário humano e para máquina.

## Catálogo de permissões (`PermissionsConst`)

| Código | Descrição | Consumido por |
|---|---|---|
| `employees.view` | Visualizar funcionários | Frontend |
| `employees.create` | Cadastrar funcionários | Frontend |
| `employees.update` | Atualizar funcionários / vincular máquina | Frontend |
| `employees.terminate` | Desligar funcionários | Frontend |
| `employees.manage_folder_access` | Criar/remover regras de acesso a pasta | Frontend |
| `employees.check_status` | Consultar o próprio status/pastas (self-check) | Conductor.Ws |
| `machines.view` | Visualizar máquinas | Frontend |
| `machines.create` | Cadastrar máquinas | Frontend |
| `machines.delete` | Remover máquinas | Frontend |
| `machines.heartbeat` | Enviar heartbeat / consultar regras de negócio | Conductor.Ws |
| `machines.report` | Enviar relatório de hardware | Agente de máquina |
| `company_customers.view` | Visualizar clientes | Frontend |
| `company_customers.create` | Cadastrar clientes | Frontend |
| `company_customers.emit_nfse` | Emitir NFS-e (individual ou em lote) | Frontend |
| `uploads.manage` | Upload de arquivos (NF-e) | — (órfã, ver nota abaixo) |
| `emails.send` | Enviar e-mail | — (órfã, ver nota abaixo) |
| `aggregate_apps.manage` | CRUD de aplicativos agregados | Frontend |
| `aggregate_apps.read` | Consultar aplicativos agregados | Conductor.Ws |
| `sales.view` | Visualizar vendas | Frontend |
| `sales.create` | Cadastrar vendas | Frontend |
| `sales.update` | Atualizar venda / registrar pagamento / sinalizar | Frontend |
| `sales.delete` | Remover vendas | Frontend |
| `services.view` | Visualizar atendimentos | Frontend |
| `services.create` | Cadastrar atendimentos | Frontend |
| `services.update` | Atualizar / sinalizar atendimentos | Frontend |
| `services.delete` | Remover atendimentos | Frontend |
| `financial_reports.view` | Visualizar relatórios financeiros e o controle mensal | Frontend |
| `it_assets.view` | Visualizar ativos de TI e baixar suas fotos | Frontend |
| `it_assets.create` | Cadastrar ativos de TI | Frontend |
| `it_assets.update` | Atualizar ativo de TI / gerenciar suas fotos | Frontend |
| `it_assets.delete` | Remover ativos de TI | Frontend |
| `it_assets.reveal_password` | Revelar a credencial de acesso do ativo em texto puro | Frontend |
| `hardware_suppliers.view` | Visualizar fornecedores de hardware | Frontend |
| `hardware_suppliers.create` | Cadastrar fornecedores de hardware | Frontend |
| `hardware_suppliers.update` | Atualizar fornecedores de hardware | Frontend |
| `hardware_suppliers.delete` | Remover fornecedores de hardware | Frontend |
| `transport_orders.view` | Visualizar corridas de transporte | Frontend |
| `transport_orders.create` | Cadastrar corridas de transporte | Frontend |
| `transport_orders.update` | Atualizar corrida / mudar status ou responsável pela cobrança | Frontend |
| `transport_orders.delete` | Remover corridas de transporte | Frontend |
| `technicians.view` | Visualizar técnicos de TI | Frontend |
| `technicians.create` | Cadastrar técnicos de TI | Frontend |
| `technicians.update` | Atualizar técnicos de TI | Frontend |
| `technicians.delete` | Remover técnicos de TI | Frontend |
| `technical_requests.view` | Visualizar chamados técnicos | Frontend |
| `technical_requests.create` | Abrir chamados técnicos | Frontend |
| `technical_requests.update` | Atualizar / agendar / mudar status de chamados | Frontend |
| `technical_requests.delete` | Remover chamados técnicos | Frontend |
| `identity.admin` | Superusuário do SkeletonApp (usuários, papéis, clients) | Frontend |
| `clients.provision` | Autoprovisionar clients de agente de máquina | Instalador do Conductor.Ws |

> ⚠️ Este catálogo é **duplicado manualmente** em
> `CustomerEmployeeAC.Api/Authorization/PermissionConstants.cs` — não existe pacote de
> contratos compartilhado entre os dois repositórios. Qualquer novo código de permissão
> precisa ser adicionado nos dois lados, com o mesmo valor de string.

> ℹ️ **Permissões órfãs**: `uploads.manage` e `emails.send` foram criadas para os endpoints
> `api/v1/files/UploadFilesAsync` e `api/v1/emails/SendEmailNfeAsync` da `CustomerEmployeeAC.Api`,
> que não existem mais. Nenhum consumidor as exige hoje. Foram mantidas no catálogo de propósito:
> removê-las exigiria uma migration destrutiva (`DELETE` em `IAM_permissions` e
> `IAM_role_permissions`) sobre bancos já em uso. Remover só numa limpeza deliberada.

## Referência de endpoints (`SkeletonApp.Api`)

| Método | Rota | Autenticação | Descrição |
|---|---|---|---|
| POST | `/v1/auth/register` | pública | cadastro de usuário |
| POST | `/v1/auth/confirm-email` | pública | confirma e-mail |
| POST | `/v1/auth/login` | pública | login e-mail/senha |
| POST | `/v1/auth/token` | pública | client credentials (máquina) |
| POST | `/v1/auth/refresh` | pública | renova access token via refresh token |
| POST | `/v1/auth/password/reset-request` | pública | solicita reset de senha |
| POST | `/v1/auth/password/reset` | pública | efetiva reset de senha |
| GET | `/v1/auth/two-factor/setup` | usuário autenticado | gera secret TOTP |
| POST | `/v1/auth/two-factor/confirm` | usuário autenticado | confirma ativação do 2FA |
| POST | `/v1/auth/two-factor/verify` | pública (parte do fluxo de login) | valida código 2FA |
| DELETE | `/v1/auth/two-factor/disable` | usuário autenticado | desativa 2FA |
| GET | `/v1/me` | usuário autenticado | perfil próprio, com papéis e permissões efetivas |
| PUT | `/v1/me` | usuário autenticado | altera o próprio nome |
| PUT | `/v1/me/password` | usuário autenticado | troca a própria senha (exige a senha atual) |
| POST | `/v1/me/logout` | usuário autenticado | revoga o próprio refresh token |
| GET | `/v1/admin/users` | `identity.admin` | lista/busca usuários (paginado, filtro por papel) |
| GET | `/v1/admin/users/{id}` | `identity.admin` | detalhe do usuário + permissões efetivas |
| POST | `/v1/admin/users` | `identity.admin` | cria usuário (senha opcional; gerada se omitida) |
| PUT | `/v1/admin/users/{id}` | `identity.admin` | altera nome e e-mail |
| DELETE | `/v1/admin/users/{id}` | `identity.admin` | remove usuário |
| PUT | `/v1/admin/users/{id}/roles` | `identity.admin` | substitui o conjunto de papéis |
| POST | `/v1/admin/users/{id}/lock` | `identity.admin` | bloqueia usuário |
| POST | `/v1/admin/users/{id}/unlock` | `identity.admin` | desbloqueia usuário |
| POST | `/v1/admin/users/{id}/password/reset` | `identity.admin` | redefine a senha (gera uma temporária se omitida) |
| POST | `/v1/admin/users/{id}/email/resend-confirmation` | `identity.admin` | reenvia o link de confirmação |
| POST | `/v1/admin/users/{id}/email/confirm` | `identity.admin` | confirma o e-mail manualmente |
| POST | `/v1/admin/users/{id}/sessions/revoke` | `identity.admin` | encerra as sessões do usuário |
| DELETE | `/v1/admin/users/{id}/two-factor` | `identity.admin` | desativa o 2FA do usuário |
| GET | `/v1/admin/roles` | `identity.admin` | lista roles |
| GET | `/v1/admin/roles/{id}` | `identity.admin` | detalhe da role + nº de usuários vinculados |
| POST | `/v1/admin/roles` | `identity.admin` | cria role + concede permissões |
| PUT | `/v1/admin/roles/{id}` | `identity.admin` | renomeia a role e substitui suas permissões |
| DELETE | `/v1/admin/roles/{id}` | `identity.admin` | remove uma role sem usuários vinculados |
| POST | `/v1/admin/users/{userId}/roles/{roleId}` | `identity.admin` | atribui role a usuário |
| DELETE | `/v1/admin/users/{userId}/roles/{roleId}` | `identity.admin` | remove role de usuário |
| GET | `/v1/admin/clients` | `identity.admin` | lista clients (sem o secret) |
| POST | `/v1/admin/clients` | `identity.admin` | cria client + retorna secret (uma única vez) |
| PUT | `/v1/admin/clients/{id}` | `identity.admin` | renomeia o client e substitui suas permissões |
| DELETE | `/v1/admin/clients/{id}` | `identity.admin` | remove client |
| POST | `/v1/admin/clients/{id}/revoke` | `identity.admin` | revoga client |
| POST | `/v1/admin/clients/{id}/reactivate` | `identity.admin` | reativa client revogado |
| POST | `/v1/admin/clients/{id}/secret/rotate` | `identity.admin` | gera novo secret mantendo ClientId e permissões |
| GET | `/v1/admin/permissions` | `identity.admin` | lista o catálogo de permissões (com o grupo de cada código) |
| POST | `/v1/provisioning/clients` | `clients.provision` | autoprovisiona um client de agente de máquina |

### Travas de segurança da administração de identidade

Quatro invariantes impedem que uma operação administrativa deixe o sistema sem saída:

- **Último administrador**: remover, bloquear ou tirar o papel de administração do único usuário
  ativo com `identity.admin` é recusado (409). Sem isso, ninguém mais conseguiria entrar no
  painel para desfazer a operação.
- **Operação sobre a própria conta**: um administrador não remove nem bloqueia a si mesmo, nem
  tira o próprio `identity.admin` (403).
- **Papel protegido**: a role `Administrator` (`RoleConst.AdministratorName`), semeada com todas
  as permissões, não pode ser renomeada, ter permissões alteradas nem ser removida (403).
- **Papel em uso**: remover uma role ainda atribuída a algum usuário é recusado (409) — a
  desatribuição precisa ser explícita, para que se veja quem perde permissões.

Os endpoints sob `/v1/admin` exigem a policy `IdentityAdmin` (`SkeletonApp.Api/Authorization/AuthorizationPolicyConst.cs`),
que checa a claim `permission = identity.admin` no token. Antes desta correção, eles usavam
apenas `.RequireAuthorization()` genérico — qualquer usuário autenticado podia criar roles,
criar clients ou bloquear/desbloquear outros usuários. Ver runbook de bootstrap abaixo para
conceder essa permissão ao primeiro administrador.

`POST /v1/provisioning/clients` exige a policy separada `ClientsProvision` (`permission =
clients.provision`), não `IdentityAdmin` — ver "Runbook: autoprovisionamento" abaixo.

## Runbook: bootstrap do primeiro administrador

Todos os endpoints sob `/v1/admin` e `/v1/admin/roles` exigem a permissão `identity.admin`.
Como não existe (propositalmente) nenhum endpoint self-service para conceder essa permissão —
seria uma escalação de privilégio óbvia — o primeiro administrador precisa ser promovido
diretamente no banco:

1. Cadastrar o usuário normalmente (`POST /v1/auth/register` + confirmação de e-mail).
   **O registro não concede papel nenhum** — é de propósito. Um usuário recém-criado recebe um
   token válido, porém sem nenhuma claim `permission`, e por isso toma 403 em qualquer endpoint
   protegido (aqui e na `CustomerEmployeeAC.Api`). Não é erro de configuração.
2. A migration inicial já semeia um papel `Administrator` com todas as permissões do catálogo,
   inclusive `identity.admin`. Vincular o usuário a esse papel:

   ```sql
   INSERT IGNORE INTO IAM_user_roles (user_id, role_id)
   SELECT u.id, r.id
   FROM IAM_users u, IAM_roles r
   WHERE u.email = 'admin@suaempresa.com' AND r.name = 'Administrator';
   ```

   > As tabelas têm o prefixo `IAM_` (ver `PermissionMapConst`/`UserMapConst`). Versões
   > anteriores deste runbook citavam `users`/`roles`/`user_roles` sem prefixo — não existem.

3. Pedir para o usuário refazer login — a claim `permission=identity.admin` só entra em um
   token novo (tokens já emitidos não são revalidados contra o banco a cada request).

Depois disso, esse usuário pode usar `POST /v1/admin/roles` para criar papéis mais restritos
para os demais administradores, sem precisar repetir este passo manual.

## Runbook: provisionar uma máquina nova para o `Conductor.Ws` (manual)

1. Chamar `POST /v1/admin/clients` (com um usuário autenticado):

   ```json
   {
     "name": "conductor-<identificador-da-maquina>",
     "permissionCodes": ["machines.heartbeat", "employees.check_status", "aggregate_apps.read"]
   }
   ```

2. Guardar a resposta — `clientSecret` só aparece **nesta resposta**, não é recuperável depois
   (só o hash BCrypt fica persistido):

   ```json
   {
     "id": "...",
     "clientId": "a1b2c3...",
     "clientSecret": "xY9...",
     "name": "conductor-...",
     "permissionCodes": ["machines.heartbeat", "employees.check_status", "aggregate_apps.read"]
   }
   ```

3. Gravar em `C:\Users\Public\nsti_settings\settings\ClientCredentials.json` na máquina de destino:

   ```json
   { "ClientId": "a1b2c3...", "ClientSecret": "xY9..." }
   ```

4. Reiniciar o `ConductorService` — o `AccessTokenProvider` lê o arquivo na primeira chamada e
   cacheia o token em memória.

Para revogar (máquina desativada ou credencial comprometida): `POST /v1/admin/clients/{id}/revoke`
(também exige `identity.admin`). `POST /v1/admin/clients/{id}/reactivate` desfaz.

## Runbook: autoprovisionamento (`Conductor.Ws` se autorregistra sem credencial humana)

Alternativa ao runbook manual acima: em vez de um admin criar um `Client` por máquina à mão,
o instalador do `Conductor.Ws` usa um **Client de provisionamento compartilhado** (mesmo
`clientId`/`clientSecret` embutido em todas as instalações) que só tem a permissão
`clients.provision`, para criar o `Client` definitivo da máquina sozinho.

Isso existe porque colocar a senha de um usuário `identity.admin` real num instalador
desatendido tem dois problemas: quebra se a conta tiver 2FA, e qualquer máquina provisionada
passaria a "conhecer" a senha de um superusuário — um raio de exposição desproporcional ao
risco de vazar o secret de um único client de máquina.

**Passo único de bootstrap (uma vez, feito por um admin):**

Criar o client de provisionamento compartilhado via `POST /v1/admin/clients`
(a mesma tela "Criar client" do frontend já lista `clients.provision` como opção de permissão):

```json
{ "name": "conductor-provisioning", "permissionCodes": ["clients.provision"] }
```

Guardar o `clientId`/`clientSecret` retornado — esse par vai embutido no instalador/pacote do
Conductor.Ws (ex.: `ProvisioningCredentials.json`), não no `ClientCredentials.json` final da
máquina.

**Fluxo automático, a cada instalação nova:**

1. No primeiro start, `Conductor.Ws` verifica se `ClientCredentials.json` já existe. Se sim, pula
   direto para o fluxo normal (`AccessTokenProvider`).
2. Se não existe: lê `ProvisioningCredentials.json` (credencial de provisionamento compartilhada).
3. `POST /v1/auth/token` com essas credenciais (`grantType: client_credentials`) → token com a
   claim `permission = clients.provision`.
4. `POST /v1/provisioning/clients` com esse token, pedindo só as permissões da lista fechada
   `PermissionsConst.ProvisionableByMachine` (`machines.heartbeat`, `machines.report`,
   `employees.check_status`, `aggregate_apps.read`):

   ```json
   {
     "name": "conductor-<uuid-da-maquina>",
     "permissionCodes": ["machines.heartbeat", "employees.check_status", "aggregate_apps.read", "machines.report"]
   }
   ```

5. Grava a resposta (`clientId`/`clientSecret` **desse** client, exclusivo da máquina) em
   `ClientCredentials.json` e segue o fluxo normal a partir daí.

O endpoint `/v1/provisioning/clients` valida no servidor que `permissionCodes` é subconjunto de
`ProvisionableByMachine` — mesmo que o secret de provisionamento vaze, quem o tiver não consegue
criar um client com `identity.admin` ou qualquer permissão fora dessa lista fechada.

Código do lado `Conductor.Ws`: `Conductor.Shared/Workers/Auth/MachineProvisioningService.cs`
(ver `D:\Projects\conductor\docs\AUTHENTICATION.md`).

A URL da SkeletonApp.Api (`AccessTokenConst.SkeletonAppBaseUrl`) **não é compilada no binário** —
é lida de `C:\Users\Public\nsti_settings\settings\SkeletonAppSettings.json`
(`{ "SkeletonAppBaseUrl": "http://host:porta/" }`) a cada renovação de token, com um valor padrão
como fallback se o arquivo não existir. Trocar de ambiente (docker local → VM de homologação →
produção) é só editar esse arquivo e reiniciar o serviço, sem recompilar o MSI.

## Segurança

- `SecretKey` em `appsettings.json` é um placeholder **curto de propósito** (`"CHANGE_ME"`, menos
  de 32 caracteres) — em produção precisa vir de variável de ambiente/secret manager, e ser
  **idêntica** nos dois lados (SkeletonApp emissor / CustomerEmployeeAC validador).
  `DependencyInjection.ValidateJwtSecretKey` falha o startup se o valor efetivo tiver menos de 32
  caracteres, exatamente para forçar essa falha a ser **barulhenta** em vez de silenciosa.
  ⚠️ Isso não é só teórico: o placeholder já foi, em algum momento, uma string >= 32 caracteres
  (`"CHANGE_ME_USE_A_STRONG_SECRET_KEY_AT_LEAST_32_CHARS"`), e o container do docker-compose
  local injetava a variável de ambiente com o nome errado (`jwt-secret-key` em vez de
  `Authentication__Jwt__SecretKey` — o nome que o binder do .NET realmente procura). Resultado:
  a validação de tamanho passava, o app subia normal, e ele assinava/validava tokens usando o
  **placeholder** silenciosamente — nenhum erro, nenhum log, só uma `CustomerEmployeeAC.Api`
  rejeitando todo token com "signature key was not found" sem pista nenhuma do motivo real. Se
  esse tipo de sintoma aparecer de novo (tokens da SkeletonApp rejeitados por outro serviço mesmo
  com o mesmo `SecretKey` no `.env`), a primeira coisa a conferir é se o nome da variável de
  ambiente dentro do container bate **exatamente** com `Authentication__Jwt__SecretKey` — usar
  `docker exec <container> printenv` não basta para descartar isso, o app pode estar caindo pro
  placeholder do `appsettings.json` em silêncio.
- Tokens de client credentials são deliberadamente curtos (15 min) — não há refresh token nesse
  grant; o cliente deve re-autenticar (reenviar `client_id`/`client_secret`) quando o token expira.
- Senhas de usuário e secrets de `Client` usam o mesmo `BCrypt` (work factor 12).
- `ClockSkew = TimeSpan.Zero` na validação do token — os hosts envolvidos precisam ter o relógio
  sincronizado (NTP), senão tokens recém-emitidos podem ser rejeitados como expirados/ainda-não-válidos.
- CORS é restrito por configuração (`Cors:AllowedOrigins`) — sem origens configuradas, nenhuma
  é liberada. Nunca configurar `AllowAnyOrigin`; a policy exige lista explícita de origens.
- A connection string do MySQL vem de variável de ambiente (`prod-skeleton-app-cs` >
  `dev-skeleton-app-cs` > `homo-skeleton-app-cs`, primeira definida vence) — ver `README.md`. Uma
  versão anterior deste código só lia `dev-skeleton-app-cs`, o que faria a aplicação subir com
  connection string vazia em homologação/produção; foi corrigido em `SkeletonApp.Infrastructure/DependencyInjection.cs`.
