# Template — Facade

Vive em: `<feature>/application/facade/` (ver [folder.rules.md](../rules/folder.rules.md)). Conecta Presentation ↔ Application, expondo signals somente-leitura (ver [architecture.rules.md](../rules/architecture.rules.md), [signals.rules.md](../rules/signals.rules.md)).

```ts
import { inject, Injectable, signal } from '@angular/core';
import { SearchEmployeeUseCase } from '../use-cases/search-employee.use-case';
import { CreateEmployeeUseCase } from '../use-cases/create-employee.use-case';
import type { Employee } from '../../domain/models/employee.model';

@Injectable({ providedIn: 'root' })
export class EmployeeFacade {
  private readonly searchEmployeeUseCase = inject(SearchEmployeeUseCase);
  private readonly createEmployeeUseCase = inject(CreateEmployeeUseCase);

  private readonly _employees = signal<readonly Employee[]>([]);
  readonly employees = this._employees.asReadonly();

  private readonly _isLoading = signal(false);
  readonly isLoading = this._isLoading.asReadonly();

  async search(term: string): Promise<void> {
    this._isLoading.set(true);
    try {
      this._employees.set(await this.searchEmployeeUseCase.execute(term));
    } finally {
      this._isLoading.set(false);
    }
  }

  async create(input: { name: string; email: string }): Promise<void> {
    const employee = await this.createEmployeeUseCase.execute(input);
    this._employees.update((list) => [...list, employee]);
  }
}
```

## Checklist antes de finalizar

- [ ] Signals expostos como `.asReadonly()` — mutação só acontece dentro da própria Facade.
- [ ] Orquestra Use Cases; não contém regra de negócio (isso é do Domain/Use Case).
- [ ] Componentes (Presentation) só conhecem a Facade, nunca o Use Case ou Repository diretamente.
- [ ] `inject()`, nunca construtor.
- [ ] Teste cobrindo 100% dos métodos públicos da Facade — ver [testing.rules.md](../rules/testing.rules.md).
