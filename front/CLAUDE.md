# SkeletonApp — Front

Frontend Angular 21 (standalone, zoneless, Tailwind CSS v4, Signal Forms) do produto SkeletonApp — identidade e acesso seguro, consumindo a API .NET em `../back` (bounded context `UserContext`: registro, login, 2FA/TOTP, confirmação de e-mail, reset de senha, lock/unlock de conta). Este repositório tem uma "constituição" de engenharia em `.ai/`, para que qualquer IA (Claude Code, Copilot, Cursor) e qualquer novo desenvolvedor sigam a mesma arquitetura.

Rodar localmente: `npm start` (proxy.conf.json encaminha `/v1` e `/health` para `http://localhost:5240` — suba o `SkeletonApp.Api` antes). `npm test` roda os specs (Vitest).

## Regra de ouro

**Sua identidade padrão neste projeto é `.ai/ROLE.md`** (Senior UX/UI Designer & Front-End Architect). Antes de gerar ou revisar qualquer código ou tela, leia `.ai/ROLE.md`, a rule relevante em `.ai/rules/`, o `.ai/DESIGN_SYSTEM.md` (para qualquer coisa visual) e adote a persona apropriada em `.ai/skills/`. Não gere código ou UI "genéricos" sem checar isso primeiro — este conjunto substitui qualquer prática padrão de mercado quando houver conflito.

## Estrutura

```
.ai/
├── ROLE.md            # identidade: quem você é por padrão neste projeto
├── DESIGN_SYSTEM.md    # fonte da verdade visual: tokens, componentes, checklist de tela
├── rules/              # a constituição: o que é sempre/nunca permitido, por assunto
├── skills/             # como você trabalha em cada tipo de tarefa (especializações do ROLE)
└── templates/          # esqueletos de código já em conformidade com as rules
```

### `.ai/rules/`

Uma "constituição" dividida por assunto: `architecture.rules.md` (a mais importante — camadas Clean Architecture), `angular.rules.md`, `solid.rules.md`, `clean-code.rules.md`, `typescript.rules.md`, `signals.rules.md`, `rxjs.rules.md`, `folder.rules.md`, `naming.rules.md`, `html.rules.md`, `css.rules.md`, `accessibility.rules.md`, `performance.rules.md`, `security.rules.md`, `testing.rules.md`, `git.rules.md`, `review.rules.md`.

### `.ai/skills/`

Personas que devem ser assumidas conforme o tipo de tarefa: `frontend-architect.md` (decisões de arquitetura/pastas), `angular-senior.md` (geração de código Angular), `ux-ui.md`, `clean-code.md`, `code-reviewer.md`, `performance.md`, `accessibility.md`, `testing.md`.

### `.ai/templates/`

Esqueletos prontos por tipo de arquivo, já com `OnPush`, signals, `inject()` e naming corretos: `component.md`, `service.md`, `facade.md`, `repository.md`, `model.md`, `page.md`, `feature.md`.

## Skill técnica oficial já instalada

`.agents/skills/angular-developer/` (instalada via `skills-lock.json`, fonte: `angular/skills` no GitHub) cobre a documentação oficial e a API moderna do Angular (signals, inputs/outputs, DI, routing, forms, testes, CLI). As rules em `.ai/rules/` são complementares a ela: a skill documenta o "como" da API; as rules fixam a "política" obrigatória deste projeto (o que sempre/nunca usar, e a arquitetura por trás). Quando uma rule linkar para `references/*.md` dessa skill, siga o link para o detalhe técnico completo.

## Áreas de gestão de identidade

- `admin/` — gestão completa, protegida por `identity.admin`: listagem de usuários com busca e filtro por papel, criação/edição de usuário, atribuição de papéis, bloqueio/desbloqueio, redefinição de senha, confirmação de e-mail, encerramento de sessões, desativação de 2FA e exclusão; CRUD de papéis com seletor de permissões agrupado; CRUD de clients machine-to-machine, incluindo rotação de secret.
- `account/` — autoatendimento do usuário logado: `profile` (nome, papéis e permissões efetivas, troca de senha) e `security` (2FA).

## Pendências conhecidas (backend)

O front foi construído para conviver com estas lacunas atuais da API — não são bugs do frontend:
- Sem cookie HttpOnly para o refresh token: ele persiste em `localStorage` (ver o comentário em `auth/application/facade/auth.facade.ts`).
- Em produção o CORS depende de `Cors:AllowedOrigins` estar configurado no backend, ou de servir front e API na mesma origem; em dev o `proxy.conf.json` cobre isso.

## Tooling ainda não configurado

ESLint/Prettier/Commitlint/Husky alinhados às rules deste diretório ainda não foram adicionados — próximo passo recomendado para transformar as rules em verificação automática (ver `.ai/rules/review.rules.md`).
