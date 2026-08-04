# RxJS Rules

Signals são o padrão deste projeto (ver [signals.rules.md](signals.rules.md)). RxJS é a exceção, não a regra.

## Quando usar RxJS

✅ Use `Observable`/operadores apenas quando:
- A fonte é intrinsecamente um stream de múltiplos eventos ao longo do tempo (WebSocket, eventos de DOM de alta frequência, `HttpClient` combinado com operadores como `debounceTime`/`switchMap` para busca com digitação).
- Você precisa compor cancelamento/concorrência (`switchMap`, `takeUntil`) de forma que `resource()`/`signal` ainda não cobre bem no projeto.

❌ Não use RxJS para estado que é apenas local a um componente/facade — isso é `signal()`/`computed()`.

## Padrões obrigatórios quando RxJS for necessário

✅ Sempre
- Consumir o observable no template com `AsyncPipe`, ou converter para signal com `toSignal()` assim que possível e trabalhar com signal daí em diante.
- Se `subscribe()` manual for inevitável (ex. efeito colateral fora do template), usar `takeUntilDestroyed()` para cancelamento automático.

❌ Nunca
- `subscribe()` sem gerenciar o unsubscribe (memory leak).
- Misturar `subscribe()` aninhado ("callback hell") — usar operadores de composição (`switchMap`, `combineLatest`, `forkJoin`).
- Lógica de negócio dentro de um operador RxJS dentro de um componente — a lógica pertence ao Use Case (Application); o componente só orquestra exibição.
