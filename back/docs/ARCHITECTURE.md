# Arquitetura de autenticação

## Domínio (`Domain/UserContext`)

| Entidade | Papel |
|---|---|
| `User` | pessoa: e-mail e senha, 2FA (TOTP), bloqueio por tentativas, redefinição de senha |
| `Role` | grupo nomeado de permissões, atribuído a usuários (N:N) |
| `Permission` | código fixo (`identity.admin`), semeado por migration |
| `Client` | credencial de máquina (`ClientId` + hash do segredo), com permissões próprias |

Um `Client` recebe permissões diretamente, sem passar por `Role`.

## Grants

**Usuário:** `POST /v1/auth/login` (mais o código, se o 2FA estiver ativo) devolve um access token
(60 min) e um refresh token (7 dias). Os dois prazos são configuráveis em `Authentication:Jwt`.

**Máquina:** `POST /v1/auth/token`

```json
{ "grantType": "client_credentials", "clientId": "...", "clientSecret": "..." }
```

Devolve um access token curto (15 min), sem refresh: o client pede outro quando expira.

## Claims

| Claim | Usuário | Client |
|---|---|---|
| `sub` | id do usuário | ClientId |
| `email`, `name`, `role` | sim | não |
| `client_name` | não | sim |
| `permission` (uma por código) | união dos papéis | permissões do client |

Uma API consumidora valida o token sem chamar esta, com os mesmos `SecretKey`, `Issuer` e
`Audience`, e autoriza pela claim `permission`.

## Permissões

As do login ficam em `PermissionsConst`; as do sistema, em `SystemPermissionsConst`. `All` junta as
duas, e dela saem o seed, o papel `Administrator` e uma policy por código, com o próprio código como
nome. No front, `permissionGuard(código)` melhora a navegação; quem protege é a policy.

## Endpoints

| Método | Rota | Acesso |
|---|---|---|
| POST | `/v1/auth/register`, `/confirm-email`, `/login`, `/token`, `/refresh` | público |
| POST | `/v1/auth/password/reset-request`, `/password/reset` | público |
| POST | `/v1/auth/two-factor/verify` | público (parte do login) |
| GET / POST / DELETE | `/v1/auth/two-factor/setup`, `/confirm`, `/disable` | sessão |
| GET, PUT | `/v1/me` | sessão |
| PUT | `/v1/me/password` | sessão |
| POST | `/v1/me/logout` | sessão |
| GET, POST | `/v1/admin/users` | `identity.admin` |
| GET, PUT, DELETE | `/v1/admin/users/{id}` | `identity.admin` |
| PUT | `/v1/admin/users/{id}/roles` | `identity.admin` |
| POST | `/v1/admin/users/{id}/lock`, `/unlock`, `/password/reset`, `/sessions/revoke` | `identity.admin` |
| POST | `/v1/admin/users/{id}/email/confirm`, `/email/resend-confirmation` | `identity.admin` |
| DELETE | `/v1/admin/users/{id}/two-factor` | `identity.admin` |
| POST, DELETE | `/v1/admin/users/{userId}/roles/{roleId}` | `identity.admin` |
| GET, POST | `/v1/admin/roles` | `identity.admin` |
| GET, PUT, DELETE | `/v1/admin/roles/{id}` | `identity.admin` |
| GET, POST | `/v1/admin/clients` | `identity.admin` |
| PUT, DELETE | `/v1/admin/clients/{id}` | `identity.admin` |
| POST | `/v1/admin/clients/{id}/revoke`, `/reactivate`, `/secret/rotate` | `identity.admin` |
| GET | `/v1/admin/permissions` | `identity.admin` |
| GET | `/health` | público |

O segredo de um client aparece só na resposta da criação ou da rotação.

## Travas da administração

- **Último administrador:** não se remove, bloqueia nem rebaixa o único usuário ativo com
  `identity.admin`.
- **Própria conta:** um administrador não se remove, não se bloqueia e não tira o próprio
  `identity.admin`.
- **Papel protegido:** `Administrator` não é renomeado, alterado nem removido.
- **Papel em uso:** um papel atribuído a alguém não é removido.

## O que fica gravado

| Dado | Como |
|---|---|
| Senha e segredo de client | hash BCrypt |
| Refresh, confirmação, redefinição e sessão temporária de 2FA | hash SHA-256 (`TokenHasher`) |
| Segredo do 2FA | AES-256-GCM (`EncryptedValue`), porque precisa ser lido de volta |

O relógio dos hosts precisa estar sincronizado: a validação do token não tem tolerância.

## Primeiro administrador

1. Cadastre o usuário e confirme o e-mail. O cadastro não concede papel algum.
2. Vincule ao papel semeado:

   ```sql
   INSERT IGNORE INTO IAM_user_roles (user_id, role_id)
   SELECT u.id, r.id FROM IAM_users u, IAM_roles r
   WHERE u.email = 'admin@example.com' AND r.name = 'Administrator';
   ```

3. Faça login de novo: a permissão só entra em token novo.
