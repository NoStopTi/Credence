# Template — Component

Vive em: `<feature>/presentation/components/<nome>/` ou `<feature>/presentation/page/` se for a página raiz da rota (ver [folder.rules.md](../rules/folder.rules.md)).

```ts
import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';

@Component({
  selector: 'app-product-card',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (product(); as product) {
      <article>
        <h3>{{ product.name }}</h3>
        <p>{{ statusLabel() }}</p>
        <button type="button" (click)="select.emit(product.id)">Selecionar</button>
      </article>
    }
  `,
})
export class ProductCardComponent {
  readonly product = input.required<Product>();
  readonly select = output<string>();

  protected readonly statusLabel = computed(() =>
    this.product().active ? 'Ativo' : 'Inativo',
  );
}
```

## Checklist antes de finalizar

- [ ] `standalone: true` e `ChangeDetectionStrategy.OnPush`.
- [ ] `input()`/`input.required()`/`model()` — nunca `@Input()`.
- [ ] `output()` — nunca `EventEmitter` manual.
- [ ] Template usa `@if`/`@for` (com `track`)/`@switch` — nunca diretivas estruturais legadas.
- [ ] Nenhuma lógica de negócio no componente — apenas chamadas à Facade e apresentação (ver [architecture.rules.md](../rules/architecture.rules.md)).
- [ ] Nome de classe/arquivo segue [naming.rules.md](../rules/naming.rules.md) (`XxxComponent` / `xxx.component.ts`).
- [ ] Acessibilidade básica (label, foco, teclado) — ver [accessibility.rules.md](../rules/accessibility.rules.md).
