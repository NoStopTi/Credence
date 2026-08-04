# Template — Model (Domain Entity)

Vive em `<feature>/domain/models/` (ver [folder.rules.md](../rules/folder.rules.md)). TypeScript puro — **nunca** importa `@angular/*`.

```ts
// domain/models/employee.model.ts
export interface Employee {
  readonly id: string;
  readonly name: string;
  readonly email: string;
  readonly active: boolean;
  readonly hiredAt: Date;
}

// Regra de domínio pura, sem dependência de Angular/HTTP
export function isEligibleForBonus(employee: Employee, minMonths: number): boolean {
  const monthsEmployed =
    (Date.now() - employee.hiredAt.getTime()) / (1000 * 60 * 60 * 24 * 30);
  return employee.active && monthsEmployed >= minMonths;
}
```

## Checklist antes de finalizar

- [ ] Zero import de `@angular/*`, `rxjs` ou APIs de browser específicas (`localStorage`, `fetch`) — ver [architecture.rules.md](../rules/architecture.rules.md).
- [ ] Propriedades `readonly`; `interface` para o formato, funções puras para regra de negócio — ver [typescript.rules.md](../rules/typescript.rules.md).
- [ ] Nome da entidade em `PascalCase` singular (`Employee`, não `Employees`/`EmployeeModel`) — ver [naming.rules.md](../rules/naming.rules.md).
- [ ] Testável sem `TestBed` — teste unitário puro cobrindo qualquer regra de negócio exportada.
