# Template — Model (Domain Entity)

Vive em `<feature>/domain/models/` (ver [folder.rules.md](../rules/folder.rules.md)). TypeScript puro — **nunca** importa `@angular/*`.

```ts
// domain/models/product.model.ts
export interface Product {
  readonly id: string;
  readonly name: string;
  readonly active: boolean;
  readonly stock: number;
}

// Regra de domínio pura, sem dependência de Angular/HTTP
export function canBeOrdered(product: Product, quantity: number): boolean {
  return product.active && quantity > 0 && quantity <= product.stock;
}
```

## Checklist antes de finalizar

- [ ] Zero import de `@angular/*`, `rxjs` ou APIs de browser específicas (`localStorage`, `fetch`) — ver [architecture.rules.md](../rules/architecture.rules.md).
- [ ] Propriedades `readonly`; `interface` para o formato, funções puras para regra de negócio — ver [typescript.rules.md](../rules/typescript.rules.md).
- [ ] Nome da entidade em `PascalCase` singular (`Product`, não `Products`/`ProductModel`) — ver [naming.rules.md](../rules/naming.rules.md).
- [ ] Testável sem `TestBed` — teste unitário puro cobrindo qualquer regra de negócio exportada.
