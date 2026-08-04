# Review Rules

Checklist obrigatório antes de aprovar qualquer PR — usado por humanos e pela persona `.ai/skills/code-reviewer.md`.

- [ ] **SOLID** — cada classe/serviço tem responsabilidade única? ([solid.rules.md](solid.rules.md))
- [ ] **Arquitetura** — a direção de dependência entre camadas foi respeitada? Domain continua livre de Angular? ([architecture.rules.md](architecture.rules.md))
- [ ] **Angular Style Guide** — standalone, signals, `inject()`, control flow moderno? ([angular.rules.md](angular.rules.md))
- [ ] **Clean Code** — limites de tamanho/parâmetros respeitados, nomes claros? ([clean-code.rules.md](clean-code.rules.md))
- [ ] **Performance** — `OnPush`, `track`, lazy loading, sem trabalho pesado em `computed`/`effect`? ([performance.rules.md](performance.rules.md))
- [ ] **Acessibilidade** — labels, contraste, navegação por teclado? ([accessibility.rules.md](accessibility.rules.md))
- [ ] **Design System** — tokens de cor/espaçamento/tipografia/raio/sombra da escala oficial, sem valores soltos? Checklist final de tela passou? ([DESIGN_SYSTEM.md §9](../DESIGN_SYSTEM.md#9-checklist-final--antes-de-considerar-uma-tela-pronta))
- [ ] **Memory leak** — toda subscription RxJS tem cancelamento (`takeUntilDestroyed` ou `AsyncPipe`)? ([rxjs.rules.md](rxjs.rules.md))
- [ ] **Signals** — uso correto de `signal`/`computed`/`linkedSignal`/`resource`, sem `effect` usado como sincronizador de estado? ([signals.rules.md](signals.rules.md))
- [ ] **Tipagem** — sem `any`, `strict` respeitado? ([typescript.rules.md](typescript.rules.md))
- [ ] **Segurança** — sem bypass de sanitização, sem secret commitado, input validado? ([security.rules.md](security.rules.md))
- [ ] **Duplicação** — lógica repetida foi extraída (sem virar abstração prematura)?
- [ ] **Complexidade** — função/componente poderia ser mais simples sem perder clareza?
- [ ] **Testes** — cobertura mínima da camada respeitada? ([testing.rules.md](testing.rules.md))
- [ ] **Nomenclatura e pastas** — segue [naming.rules.md](naming.rules.md) e [folder.rules.md](folder.rules.md)?
