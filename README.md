# Nome do Sistema

Base de acesso em .NET 11 + Angular: cadastro, login, confirmação de e-mail, recuperação de senha,
2FA (TOTP), bloqueio por tentativas, perfil e administração de usuários, papéis, permissões e
clients de API.

<!--#if (false) -->
## Criar um sistema novo

```powershell
dotnet new install <pasta-do-esqueleto>   # uma vez por máquina; a pasta é lida ao vivo
dotnet new skeleton-app -n OrderDesk --title "Central de Pedidos"
cd OrderDesk
git init
```

Depois, siga "Rodar o sistema" dentro da pasta criada.

<!--#endif -->
## Rodar o sistema

Pré-requisitos: SDK do .NET 11, Node.js 24.18 ou mais novo e Docker.

```powershell
cp .env.example .env        # preencher as senhas e as duas chaves, sempre novas
docker compose --profile dev up -d --build
cd back
dotnet tool restore
dotnet ef database update --project SkeletonApp.Infrastructure --startup-project SkeletonApp.Api
```

| Endereço | O que é |
|---|---|
| http://localhost:5371 | Telas |
| http://localhost:5370/health | API |
| http://localhost:8025 | Caixa de e-mail de desenvolvimento (Mailpit) |

Portas ocupadas, ou outro sistema rodando na mesma máquina: defina no `.env` `API_PORT`,
`FRONT_PORT`, `DB_PORT`, `MAIL_UI_PORT` e `MAIL_SMTP_PORT`, e acerte junto a porta do banco dentro
da connection string, a de `App__PublicUrl` e, fora do Docker, a de `Email__SmtpPort`.

O `dotnet ef database update` só deve rodar num banco novo ou já criado por este sistema.

O banco e o usuário da aplicação (`DB_NAME`, `DB_USER`, `DB_PASSWORD`) são criados por
`db/init-app-database.sh` só na primeira subida, com o volume vazio. Em HOM e PRO, crie um banco cujo
dono não seja superusuário.

### Primeiro administrador

Cadastre-se, confirme o e-mail pelo link que chega no Mailpit e promova o usuário no banco:

```sql
INSERT INTO iam_user_roles (user_id, role_id)
SELECT u.id, r.id FROM iam_users u, iam_roles r
WHERE u.email = '<seu e-mail>' AND r.name = 'Administrator'
ON CONFLICT DO NOTHING;
```

O console do banco é `docker compose exec db psql -U <DB_USER> -d <DB_NAME>`.

A promoção é manual de propósito: um endpoint público para isso deixaria qualquer um virar
administrador. Entre de novo em seguida, porque a permissão só vai em token novo.

## Manter atualizado

Antes de criar um sistema novo, rode no esqueleto:

- em `back/`: `dotnet list package --outdated` e `dotnet list package --vulnerable --include-transitive`;
- em `front/`: `npm outdated` e `npm audit`.

Angular sobe sempre por `npx ng update @angular/core @angular/cli`, uma versão principal por vez, e o
TypeScript fica no que o Angular aceitar. Ao subir o .NET, confira **primeiro** se o conector do
banco (`Npgsql.EntityFrameworkCore.PostgreSQL`) já tem versão para ele. Uma versão principal nova do
PostgreSQL não abre o volume da anterior: migre os dados com `pg_dump` ou `pg_upgrade`.

## O que cada sistema define

Cada característica tem um ponto de entrada:

| Característica | Onde definir | Como |
|---|---|---|
| Nomes (sistema, projetos C#, banco, containers, token) | Comando `dotnet new` | `-n` e `--title` preenchem tudo na criação |
| Frase de apoio | `front/src/app/core/config/app-identity.constants.ts` | Editar `tagline` |
| Cores e fonte | `front/src/theme.css` | Editar os tokens; todas as telas acompanham |
| Logo e favicon | `front/public/branding/` | Trocar os dois arquivos, com os mesmos nomes |
| Permissões que existem | `back/SkeletonApp.Domain/SharedContext/Permissions/SystemPermissionsConst.cs` | Acrescentar os códigos; a tela de papéis passa a mostrá-los |
| Permissões no front | `front/src/app/core/config/system-permissions.constants.ts` | Espelhar os códigos usados nas rotas |

O `UserContext` (back) e as pastas `auth/`, `account/` e `admin/` (front) são o login. Não os edite
no sistema novo: se precisar, falta um ponto de entrada na base, e é nela que se corrige.

## Acrescentar a primeira funcionalidade

1. **Permissões:** os códigos em `SystemPermissionsConst` (`orders.view`, `orders.create`…) e as
   linhas em `All`. Espelhe no front os que protegem rotas.
2. **Domínio:** `Domain/OrderContext/`, ao lado de `UserContext`. Não misture regra de negócio no
   `UserContext`.
3. **Application, Infrastructure e Api:** mesmo desenho do `UserContext` (caso de uso, repositório,
   mapeamento). O endpoint leva `.RequireAuthorization(SystemPermissionsConst.Orders.View)`.
4. **Migration:** uma só, com a tabela e as permissões. O papel `Administrator` recebe as novas
   sozinho, pelo seed.
5. **Front:** pasta `orders/` com as quatro camadas, a rota em `app.routes.ts` com
   `permissionGuard` e o link no cabeçalho.

Mais detalhes: [back](back/README.md), [front](front/README.md) e
[arquitetura](back/docs/ARCHITECTURE.md).
