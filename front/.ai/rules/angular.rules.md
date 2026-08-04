# Angular Rules

Convenções obrigatórias de API do Angular para este projeto. Para o "como" detalhado de cada API, use as referências da skill `angular-developer` (`.agents/skills/angular-developer/references/`).

## Componentes

✅ Sempre
- Standalone components (`ng generate component --standalone`, padrão desde o Angular 19+).
- `ChangeDetectionStrategy.OnPush` em todo componente.
- `input.required<T>()`, `input<T>()` e `model<T>()` para entradas.
- `output<T>()` para saídas.
- `inject()` para qualquer dependência, inclusive dentro do construtor se necessário.

❌ Nunca
- `NgModule` para código novo (só é aceitável em manutenção de código legado já existente).
- `@Input()` / `@Output()` / `EventEmitter` em componentes novos.
- Injeção via parâmetros de construtor (`constructor(private x: X)`).

## Estado e reatividade

✅ Sempre
- `signal()` / `computed()` para estado local e derivado.
- `effect()` apenas para efeitos colaterais reais (log, sincronizar com API externa ao Angular). Ver [signals.rules.md](signals.rules.md).

❌ Nunca
- `BehaviorSubject`/`Subject` para estado que é puramente local a um componente ou facade.

## Template / Control Flow

✅ Sempre
- `@if`, `@for`, `@switch`, `@defer`.
- `track` obrigatório em todo `@for` (ver [performance.rules.md](performance.rules.md)).

❌ Nunca
- `*ngIf`, `*ngFor`, `*ngSwitch`.

## Formulários

✅ Sempre
- **Signal Forms** (`@angular/forms/signals`: `form()`, `FormField`, `submit()`, validadores como `required`/`email`/`pattern`/`minLength`) para todo formulário — padrão obrigatório em Angular v21+ conforme a skill `angular-developer` ([signal-forms.md](../../.agents/skills/angular-developer/references/signal-forms.md)).
- Modelo do formulário como `signal()` sem `null`/`undefined` (usar `''`, `0`, `[]` como valores iniciais).
- Validação cruzada (ex. confirmar senha) via `validate()` com `valueOf()`.

❌ Nunca
- `FormControl`/`FormGroup`/`FormArray`/`FormBuilder`/`ReactiveFormsModule` em código novo — Signal Forms substitui Reactive Forms por completo neste projeto.
- `[value]`/`[disabled]`/`[readonly]` manuais em conjunto com `[formField]` — essas props já são controladas pela diretiva.

## Routing

✅ Sempre
- Toda feature é lazy-loaded via `loadChildren`/`loadComponent`.

❌ Nunca
- Importar páginas/feature de outro módulo diretamente no bundle principal.

## Referência oficial

Para detalhes de API (inputs, outputs, DI, signals, forms, routing, testes, CLI), consulte `.agents/skills/angular-developer/SKILL.md` e as referências em `.agents/skills/angular-developer/references/`.
