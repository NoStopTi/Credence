# Performance Rules

Referências: [loading-strategies.md](../../.agents/skills/angular-developer/references/loading-strategies.md), [rendering-strategies.md](../../.agents/skills/angular-developer/references/rendering-strategies.md). Diretrizes de UI de baixo custo (SVG, animações leves): [DESIGN_SYSTEM.md §6](../DESIGN_SYSTEM.md#6-performance-aplicada-a-ui).

## Obrigatório

✅ Sempre
- `ChangeDetectionStrategy.OnPush` em todo componente (ver [angular.rules.md](angular.rules.md)).
- `track` em todo `@for` — nunca deixar o Angular re-renderizar a lista inteira a cada mudança.
- `@defer` para conteúdo abaixo da dobra ou não crítico ao primeiro render (widgets pesados, gráficos, seções secundárias).
- Toda feature lazy-loaded via rotas (code splitting automático por rota).
- Imagens com dimensão explícita (`width`/`height`) e formato otimizado; usar `NgOptimizedImage` quando aplicável.

## Monitorar

- Orçamento de bundle por rota (definido em `angular.json` quando o projeto for criado) — alertar quando uma feature ultrapassar o orçamento.
- Core Web Vitals (LCP, INP, CLS) como critério de aceite de PRs que mexem em telas de alto tráfego.
- SSR/hydration (ver [rendering-strategies.md](../../.agents/skills/angular-developer/references/rendering-strategies.md)) para rotas onde SEO/first paint importam.

❌ Nunca
- `effect()`/`computed()` fazendo trabalho pesado (loops grandes, parsing) a cada emissão — memoizar ou mover para o momento certo.
- Subscriptions RxJS não canceladas acumulando ao longo da navegação (ver [rxjs.rules.md](rxjs.rules.md)).
