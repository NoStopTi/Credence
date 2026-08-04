# Signals Rules

Referência de API completa: [signals-overview.md](../../.agents/skills/angular-developer/references/signals-overview.md), [linked-signal.md](../../.agents/skills/angular-developer/references/linked-signal.md), [resource.md](../../.agents/skills/angular-developer/references/resource.md), [effects.md](../../.agents/skills/angular-developer/references/effects.md).

## Quando usar cada primitiva

- **`signal()`**: estado local mutável (ex. filtro selecionado, item aberto).
- **`computed()`**: qualquer valor derivado de um ou mais signals. Se você se pega chamando um `effect()` só para atualizar outro signal, isso deveria ser `computed()`.
- **`linkedSignal()`**: estado gravável que precisa "resetar"/recalcular quando uma fonte muda, mas continua editável pelo usuário depois (ex. seleção que reseta quando a lista de opções muda).
- **`resource()`**: qualquer dado assíncrono vindo de fora do Angular (API, storage). É o padrão para estado de servidor — não usar `signal` + `effect` manual para simular fetch.
- **`effect()`**: apenas para efeitos colaterais reais fora do grafo reativo do Angular (log, integração com biblioteca de terceiros via DOM, sincronizar com `localStorage`). Nunca para derivar/sincronizar estado interno do próprio app.

## Regras

✅ Sempre
- Signals expostos por Facades como `Signal<T>` somente-leitura (`.asReadonly()`); a mutação acontece só dentro da Facade/Use Case.
- `computed()` deve ser puro (sem side effects, sem chamadas HTTP).

❌ Nunca
- `effect()` para sincronizar um signal com outro (usar `computed`/`linkedSignal`).
- Ler/escrever signals fora de contexto de injeção sem `runInInjectionContext` quando exigido pela API (ver [injection-context.md](../../.agents/skills/angular-developer/references/injection-context.md)).
