# Template — Service (Use Case)

Vive em: `<feature>/application/use-cases/` (ver [folder.rules.md](../rules/folder.rules.md)). Um serviço = um caso de uso (ver [solid.rules.md](../rules/solid.rules.md)).

```ts
import { inject, Injectable } from '@angular/core';
import { PRODUCT_REPOSITORY } from '../../domain/repositories/product.repository';
import type { Product } from '../../domain/models/product.model';

@Injectable({ providedIn: 'root' })
export class CreateProductUseCase {
  private readonly repository = inject(PRODUCT_REPOSITORY);

  async execute(input: CreateProductInput): Promise<Product> {
    return this.repository.create(input);
  }
}

export interface CreateProductInput {
  readonly name: string;
  readonly email: string;
}
```

## Checklist antes de finalizar

- [ ] Uma única responsabilidade/caso de uso por classe (`CreateXxxUseCase`, não `XxxService` genérico) — ver [solid.rules.md](../rules/solid.rules.md).
- [ ] Depende da **interface** do repositório (Domain), nunca da implementação concreta — ver [architecture.rules.md](../rules/architecture.rules.md).
- [ ] `inject()`, nunca injeção via construtor.
- [ ] ≤ 20 linhas por método, ≤ 250 linhas na classe — ver [clean-code.rules.md](../rules/clean-code.rules.md).
- [ ] Teste unitário cobrindo 100% do caso de uso, sem `TestBed` — ver [testing.rules.md](../rules/testing.rules.md).
