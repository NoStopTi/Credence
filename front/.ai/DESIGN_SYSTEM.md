# Design System — Credence Front

Fonte da verdade visual do projeto. Qualquer componente, tela ou estilo gerado — por IA ou por humano — deve estar em conformidade com este documento antes de ser considerado pronto. Complementa [ROLE.md](ROLE.md) (quem você é) e [.ai/skills/ux-ui.md](skills/ux-ui.md) (como você trabalha).

As cores de marca abaixo refletem a identidade visual oficial da No Stop TI (verde-petróleo + preto, ver `D:\Projects\site\logos`). Qualquer nova cor de marca deve seguir a mesma estrutura de tokens (nomes semânticos, escala, contraste).

---

## 1. Filosofia

**Less is more.** Cada elemento precisa ter um propósito — se removê-lo não muda o entendimento da tela, ele não deveria estar lá.

A interface deve parecer construída por produtos como Microsoft, Google, Apple, Stripe, Linear, Notion, Vercel, Atlassian, GitHub. Nunca deve parecer um sistema legado.

Evite excesso de: cores, bordas, ícones, textos, sombras, informação por tela.

---

## 2. Hierarquia visual

Toda tela segue esta ordem de leitura, de cima para baixo:

```
Título principal
     ↓
Descrição / contexto
     ↓
Ações principais
     ↓
Conteúdo
     ↓
Ações secundárias
```

Nunca mais de uma ação primária por seção (ver §7 Botões).

---

## 3. Tokens de design

### 3.1 Cor

Paleta final da marca — **No Stop TI (verde-petróleo)** (ver `src/styles.css` para os valores de dark mode também):

| Token | Valor | Uso |
|---|---|---|
| `--color-primary` | `#228269` | Ação principal, links, foco de marca |
| `--color-primary-hover` | `#1B6B55` | Hover/active do primário |
| `--color-secondary` | `#64748B` | Ações secundárias, elementos de apoio |
| `--color-success` | `#16A34A` | Confirmação, sucesso |
| `--color-warning` | `#D97706` | Alerta, atenção, acento de marca (usar com moderação) |
| `--color-error` | `#DC2626` | Erro, ação destrutiva |
| `--color-bg` | `#FFFFFF` | Fundo padrão |
| `--color-bg-subtle` | `#F8FAFC` | Fundo de seções/cards secundários |
| `--color-border` | `#E2E8F0` | Bordas discretas |
| `--color-text` | `#0F172A` | Texto principal |
| `--color-text-muted` | `#64748B` | Texto auxiliar/legenda |

> O primário era `#178A63` até 2026-09-09. Mudou para `#228269`, que é o verde amostrado no
> próprio arquivo da logo (`site/NostopTi/public/assets/logo.png`, na letra "Ti") e já era o
> primário do site público da marca. Os três produtos (site, Credence e CustomerEmployeeAC) usam
> o mesmo valor agora — antes cada um tinha o seu verde. Contraste 4.7:1 com texto branco, então
> segue válido como fundo de botão.

#### Superfície escura da marca (`ink-*`)

A moldura do produto (cabeçalho, rodapé) e todo hero de marca ficam sobre esta família, que é
**sempre escura**: ela não acompanha o claro/escuro do sistema, porque é o fundo sobre o qual a
logo e o campo de partículas foram desenhados. Só o tema de alto contraste a achata para
branco/preto. Substitui o antigo `--color-hero-ink`, que era um token isolado só para o véu do
hero da home.

| Token | Valor | Uso |
|---|---|---|
| `--color-ink` | `#04110F` | Fundo da moldura e dos heroes |
| `--color-ink-soft` | `#0A201C` | Superfície elevada sobre a tinta (hover, botão secundário) |
| `--color-ink-raised` | `#0E2A25` | Segundo nível de elevação sobre a tinta |
| `--color-ink-border` | `#17423B` | Bordas sobre a tinta |
| `--color-ink-text` | `#E8FBF6` | Texto principal sobre a tinta |
| `--color-ink-muted` | `#93B8B0` | Texto auxiliar sobre a tinta |
| `--color-accent` | `#2ECFA3` | Acento sobre a tinta (só legível sobre fundo escuro) |
| `--color-accent-hover` | `#59E2BD` | Hover do acento |
| `--color-particle` | `#D6ECE4` | Partícula do campo de constelação |
| `--color-particle-link` | `#7FD8BD` | Linha entre partículas |

Regras:
- Uma cor principal, uma secundária, três semânticas (sucesso/alerta/erro). Nada além disso sem justificativa.
- Muito branco, muito espaço vazio — evitar interfaces "pesadas".
- Todo par texto/fundo deve atingir contraste mínimo AA (ver §11).
- Dark mode (quando aplicável) espelha os mesmos tokens semânticos com valores próprios — nunca `#000`/`#fff` puros.
- Sobre a tinta, usar os tokens `ink-*`/`accent` — nunca `text-white` ou `bg-white/10`, que não acompanham o tema de alto contraste.
- `--color-accent` só existe sobre fundo escuro; sobre superfície clara o token de marca é `--color-primary`.

### 3.2 Tipografia

Fonte principal: **Inter**. Alternativas aceitas: Roboto, Open Sans, Segoe UI.

| Nível | Tamanho | Peso | Uso |
|---|---|---|---|
| H1 | 36px | 700 | Título de página |
| H2 | 30px | 700 | Título de seção |
| H3 | 24px | 600 | Subtítulo/card destacado |
| H4 | 20px | 600 | Título de componente |
| Texto | 16px | 400 | Corpo padrão |
| Auxiliar | 14px | 400 | Descrições, metadados |
| Legenda | 12px | 400 | Labels de tabela, timestamps |

Altura de linha: 140%–170%. Nunca menor que 140% para texto corrido.

### 3.3 Espaçamento (grid de 8px)

Escala única, sem valores fora dela: `4, 8, 12, 16, 24, 32, 40, 48, 64, 80`.

- `4`/`8` — espaçamento interno de elementos pequenos (ícone + texto).
- `16`/`24` — padding de componentes (card, input, botão).
- `32`/`48` — espaçamento entre seções.
- `64`/`80` — espaçamento entre blocos de página.

### 3.4 Raio de borda

`4px, 6px, 8px, 12px, 16px`. Escolher um valor e mantê-lo consistente por tipo de componente (ex. todos os botões usam `8px`, todos os cards usam `12px`) — nunca misturar vários valores no mesmo tipo de elemento.

### 3.5 Sombra (elevação)

Poucas sombras, discretas: `shadow-sm`, `shadow`, `shadow-md`. Evitar sombras exageradas ou múltiplas camadas de sombra no mesmo elemento.

### 3.6 Breakpoints

| Nome | Largura mínima | Referência |
|---|---|---|
| `sm` | 640px | Mobile grande |
| `md` | 768px | Tablet |
| `lg` | 1024px | Desktop |
| `xl` | 1280px | Desktop grande |

Projeto corporativo (dashboards/ERP/CRM) → **Desktop first**, depois Tablet, depois Mobile. Portais públicos/landing pages (ex. a home de marketing) → Mobile first. Decida por tela, documente a decisão no PR quando não for óbvia.

### 3.7 Ícones

Biblioteca: **Lucide Icons**. Tamanhos permitidos: `16px`, `20px`, `24px`. Nunca misturar bibliotecas de ícones no mesmo projeto.

### 3.8 Microinterações

Transições de `150ms` a `250ms` em hover, focus, click, expand/collapse, fade. Nunca animações longas ou exageradas que atrasem a percepção de resposta.

---

## 4. Biblioteca de componentes

### Botões

- **Primário**: fundo sólido (`--color-primary`). Máximo um por seção.
- **Secundário**: outline.
- **Terciário**: ghost (sem borda, sem fundo).
- Estados obrigatórios: default, hover, focus, active, disabled, loading (spinner substitui o label ou fica ao lado, nunca trava o layout).
- Área clicável mínima de 44×44px (ver §11).

### Inputs

Sempre: label, placeholder (quando ajuda, nunca substituindo o label), mensagem de erro, mensagem de ajuda quando necessário.

Estados obrigatórios: default, hover, focus, disabled, error, success.

### Cards

Padding interno consistente (§3.3), título, descrição, ação, borda discreta (`--color-border`), pouca sombra (`shadow-sm`), boa separação entre cards (mínimo `16px`).

### Tabelas

Cabeçalho destacado (peso/cor), linhas com hover, alternância discreta de fundo quando ajudar legibilidade, ordenação por coluna, filtro, pesquisa, paginação, responsivas (colapsar para cards em mobile quando a tabela for larga demais).

### Formulários

Dividir formulários longos em etapas/seções. Agrupar campos relacionados. Máximo de duas colunas. Mostrar progresso em formulários multi-etapa. Salvar automaticamente quando o risco de perda de dados for alto (ex. formulários longos).

### Navegação

Menu simples, poucos níveis de profundidade. Breadcrumb quando a hierarquia de páginas for maior que 2 níveis. Sempre indicar a página/item atual (estado ativo visualmente distinto).

### Feedback

Toda ação do usuário tem retorno visual imediato: loading, skeleton (para carregamento de conteúdo, não spinner genérico em telas inteiras), toast/snackbar (ações rápidas), dialog de confirmação (ações destrutivas), mensagens claras de erro e sucesso.

### Layout

Grid como base; Flexbox para alinhamento interno de componentes. Alinhamentos consistentes — nunca elementos "quase alinhados".

---

## 5. Acessibilidade (WCAG 2.2 AA)

- Contraste mínimo AA: 4.5:1 texto normal, 3:1 texto grande/ícones.
- Toda a interface operável só por teclado (Tab, Enter/Space, Esc, setas em listas/menus).
- Foco sempre visível (`:focus-visible`), nunca removido sem substituto.
- `aria-*` correto em componentes sem semântica nativa (ver [angular-aria.md](../.agents/skills/angular-developer/references/angular-aria.md)).
- Área de toque mínima de 44×44px em qualquer elemento interativo (mobile).
- Nenhuma informação transmitida apenas por cor (usar ícone/texto junto).

Regra normativa completa em [accessibility.rules.md](rules/accessibility.rules.md).

## 6. Performance aplicada a UI

Lazy loading de rotas e imagens, code splitting por rota, SVG como formato preferencial de ícone/ilustração simples, evitar animações pesadas (transform/opacity são baratas; animar `width`/`height`/`box-shadow` em massa não é). Regra normativa completa em [performance.rules.md](rules/performance.rules.md).

## 7. Componentização

Todo componente visual é reutilizável e vive em `presentation/components/` da feature ou, se genuinamente cross-feature, em um design system compartilhado pequeno e curado (nunca um `shared/` genérico — ver [folder.rules.md](rules/folder.rules.md)). Separar sempre UI, lógica, estado e serviços (ver [architecture.rules.md](rules/architecture.rules.md)).

## 8. Tailwind + Angular

Este projeto usa **Tailwind CSS v4** — configuração via CSS (`@theme` em `src/styles.css`), **nunca** `tailwind.config.js` nem diretivas `@tailwind base/components/utilities` (isso é v3 e quebra o build v4). Ver [tailwind-css.md](../.agents/skills/angular-developer/references/tailwind-css.md).

- Tokens deste documento (§3.1) declarados em `@theme { --color-primary: #178A63; ... }` — o Tailwind v4 gera automaticamente as classes utilitárias (`bg-primary`, `text-primary`, `border-primary` etc.). Nunca hexadecimais soltos direto na classe (`bg-[#178A63]`), sempre o token semântico.
- Espaçamento e raio de borda **não** têm tokens customizados — a escala padrão do Tailwind (`p-1`…`p-20`, `rounded-sm`…`rounded-2xl`) já corresponde à escala de 8px e aos raios de §3.4; use as classes padrão diretamente.
- Fonte: `--font-sans: 'Inter', ...` em `@theme`, aplicada globalmente via `body { font-family: var(--font-sans); }`.
- Dark mode: mesmos tokens redefinidos dentro de `@media (prefers-color-scheme: dark) { :root { ... } }` no mesmo `styles.css` — nunca uma segunda folha de estilos paralela.
- Componentes Angular consomem as classes utilitárias no template; estilos verdadeiramente específicos do componente (que não se repetem) ficam no `styles`/`styleUrl` do componente, respeitando [css.rules.md](rules/css.rules.md).
- Nunca duplicar um valor de cor fora da escala de tokens — se precisar de uma cor nova, ela entra no `@theme`, não numa classe arbitrária isolada.

---

## 9. Checklist final — antes de considerar uma tela pronta

- [ ] Está bonita e limpa, sem poluição visual?
- [ ] Existe hierarquia visual clara (§2)?
- [ ] Há espaço em branco suficiente?
- [ ] O usuário entende a tela em menos de 5 segundos?
- [ ] Todos os tokens usados vêm da escala oficial (cor, espaçamento, raio, sombra — §3)?
- [ ] Nenhum botão primário duplicado na mesma seção?
- [ ] Todo input tem label, e estados de erro/sucesso estão implementados?
- [ ] Toda ação assíncrona tem feedback visual (loading/skeleton/toast)?
- [ ] Passa no checklist de [accessibility.rules.md](rules/accessibility.rules.md)?
- [ ] Parece um produto profissional — você usaria isso diariamente?

Se qualquer resposta for "não", refine antes de entregar.
