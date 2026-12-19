# Template — Feature (routes.ts)

Vive na raiz da pasta da feature: `<feature>/routes.ts` (ver [folder.rules.md](../rules/folder.rules.md)). Referências de rotas/lazy loading: [define-routes.md](../../.agents/skills/angular-developer/references/define-routes.md), [loading-strategies.md](../../.agents/skills/angular-developer/references/loading-strategies.md).

```ts
// product/routes.ts
import { Routes } from '@angular/router';

export const PRODUCT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./presentation/page/product-list.page').then((m) => m.ProductListPage),
  },
  {
    path: ':id',
    loadComponent: () =>
      import('./presentation/page/product-detail.page').then((m) => m.ProductDetailPage),
  },
];
```

```ts
// app.routes.ts (registro lazy da feature inteira)
{
  path: 'products',
  loadChildren: () => import('./product/routes').then((m) => m.PRODUCT_ROUTES),
}
```

## Checklist de uma feature completa

Ao criar uma feature nova, verifique quais destes arquivos ela precisa (nem toda feature precisa de todos):

- [ ] [model.md](model.md) — pelo menos uma entidade de Domain.
- [ ] [repository.md](repository.md) — interface (Domain) + implementação (Infrastructure), se a feature busca/persiste dados.
- [ ] [service.md](service.md) — um Use Case por operação de negócio.
- [ ] [facade.md](facade.md) — uma Facade conectando Presentation à Application.
- [ ] [page.md](page.md) — uma Page por rota.
- [ ] [component.md](component.md) — componentes de apresentação reutilizados dentro da feature.
- [ ] `routes.ts` — lazy, registrado no roteador pai via `loadChildren`.
- [ ] Guards/resolvers (se necessário) — ver [route-guards.md](../../.agents/skills/angular-developer/references/route-guards.md) e [data-resolvers.md](../../.agents/skills/angular-developer/references/data-resolvers.md).
- [ ] Testes cobrindo Use Cases/Repository/Facade a 100% — ver [testing.rules.md](../rules/testing.rules.md).
