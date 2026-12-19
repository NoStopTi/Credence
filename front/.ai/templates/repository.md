# Template — Repository

Interface vive em `<feature>/domain/repositories/` (Domain, sem Angular). Implementação vive em `<feature>/infrastructure/repositories/` (ver [folder.rules.md](../rules/folder.rules.md), [architecture.rules.md](../rules/architecture.rules.md)).

```ts
// domain/repositories/product.repository.ts — TypeScript puro, sem @angular/*
import { InjectionToken } from '@angular/core';
import type { Product } from '../models/product.model';

export interface ProductRepository {
  search(term: string): Promise<Product[]>;
  create(input: { name: string; email: string }): Promise<Product>;
}

export const PRODUCT_REPOSITORY = new InjectionToken<ProductRepository>('ProductRepository');
```

```ts
// infrastructure/repositories/http-product.repository.ts
import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import type { ProductRepository } from '../../domain/repositories/product.repository';
import type { Product } from '../../domain/models/product.model';
import type { ProductResponseDto } from '../dtos/product-response.dto';
import { toProduct } from '../mappers/product.mapper';

@Injectable({ providedIn: 'root' })
export class HttpProductRepository implements ProductRepository {
  private readonly http = inject(HttpClient);

  async search(term: string): Promise<Product[]> {
    const response = await firstValueFrom(
      this.http.get<ProductResponseDto[]>('/api/products', { params: { term } }),
    );
    return response.map(toProduct);
  }

  async create(input: { name: string; email: string }): Promise<Product> {
    const response = await firstValueFrom(
      this.http.post<ProductResponseDto>('/api/products', input),
    );
    return toProduct(response);
  }
}
```

```ts
// providers (registro da implementação contra a interface do Domain)
{ provide: PRODUCT_REPOSITORY, useClass: HttpProductRepository }
```

## Checklist antes de finalizar

- [ ] Interface no Domain, sem nenhum import de `@angular/*`/`rxjs`.
- [ ] Implementação concreta só em Infrastructure, nomeada `<Origem>XxxRepository` (`HttpProductRepository`).
- [ ] Mapeamento DTO → Model isolado em um mapper, nunca DTO vazando para Domain/Application/Presentation.
- [ ] Registrado via `InjectionToken` + `provide`/`useClass`, nunca instanciado com `new` em um Use Case.
- [ ] Teste com HTTP mockado cobrindo 100% dos métodos — ver [testing.rules.md](../rules/testing.rules.md).
