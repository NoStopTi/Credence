# HTML Rules

Hierarquia visual e especificação de componentes: [DESIGN_SYSTEM.md](../DESIGN_SYSTEM.md).

## Semântica

✅ Sempre
- Elementos semânticos (`<button>`, `<nav>`, `<header>`, `<main>`, `<section>`, `<article>`) em vez de `<div>`/`<span>` genéricos para tudo.
- Um único `<h1>` por página; hierarquia de headings sem pular nível.
- `<label>` associado a todo input de formulário (via `for`/`id` ou envolvendo o control).

❌ Nunca
- `<div (click)="...">` fazendo o papel de botão — use `<button>` (acessibilidade e foco de teclado de graça).

## Control Flow

✅ Sempre
- `@if`, `@for` (com `track` obrigatório), `@switch`, `@defer` — ver [angular.rules.md](angular.rules.md).
- Lógica de apresentação (formatação, condição complexa) resolvida em `computed()`/getter no `.ts`, não expressões complexas dentro do template.

❌ Nunca
- `*ngIf`, `*ngFor`, `*ngSwitch`.
- Chamada de método com efeito colateral dentro do binding de template (ex. `{{ calculateAndLog() }}`).

## Atributos e binding

- Preferir `[class.xxx]="condicao"` a montar strings de classe manualmente.
- Atributos ARIA e `role` seguem [accessibility.rules.md](accessibility.rules.md).
