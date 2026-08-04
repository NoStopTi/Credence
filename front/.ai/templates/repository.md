# Template — Repository

Interface vive em `<feature>/domain/repositories/` (Domain, sem Angular). Implementação vive em `<feature>/infrastructure/repositories/` (ver [folder.rules.md](../rules/folder.rules.md), [architecture.rules.md](../rules/architecture.rules.md)).

```ts
// domain/repositories/employee.repository.ts — TypeScript puro, sem @angular/*
import { InjectionToken } from '@angular/core';
import type { Employee } from '../models/employee.model';

export interface EmployeeRepository {
  search(term: string): Promise<Employee[]>;
  create(input: { name: string; email: string }): Promise<Employee>;
}

export const EMPLOYEE_REPOSITORY = new InjectionToken<EmployeeRepository>('EmployeeRepository');
```

```ts
// infrastructure/repositories/http-employee.repository.ts
import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import type { EmployeeRepository } from '../../domain/repositories/employee.repository';
import type { Employee } from '../../domain/models/employee.model';
import type { EmployeeResponseDto } from '../dtos/employee-response.dto';
import { toEmployee } from '../mappers/employee.mapper';

@Injectable({ providedIn: 'root' })
export class HttpEmployeeRepository implements EmployeeRepository {
  private readonly http = inject(HttpClient);

  async search(term: string): Promise<Employee[]> {
    const response = await firstValueFrom(
      this.http.get<EmployeeResponseDto[]>('/api/employees', { params: { term } }),
    );
    return response.map(toEmployee);
  }

  async create(input: { name: string; email: string }): Promise<Employee> {
    const response = await firstValueFrom(
      this.http.post<EmployeeResponseDto>('/api/employees', input),
    );
    return toEmployee(response);
  }
}
```

```ts
// providers (registro da implementação contra a interface do Domain)
{ provide: EMPLOYEE_REPOSITORY, useClass: HttpEmployeeRepository }
```

## Checklist antes de finalizar

- [ ] Interface no Domain, sem nenhum import de `@angular/*`/`rxjs`.
- [ ] Implementação concreta só em Infrastructure, nomeada `<Origem>XxxRepository` (`HttpEmployeeRepository`).
- [ ] Mapeamento DTO → Model isolado em um mapper, nunca DTO vazando para Domain/Application/Presentation.
- [ ] Registrado via `InjectionToken` + `provide`/`useClass`, nunca instanciado com `new` em um Use Case.
- [ ] Teste com HTTP mockado cobrindo 100% dos métodos — ver [testing.rules.md](../rules/testing.rules.md).
