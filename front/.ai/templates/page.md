# Template — Page

Vive em `<feature>/presentation/page/` (ver [folder.rules.md](../rules/folder.rules.md)). É o componente raiz de uma rota lazy — compõe componentes menores e consome a Facade.

```ts
import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { EmployeeFacade } from '../../application/facade/employee.facade';
import { EmployeeCardComponent } from '../components/employee-card/employee-card.component';

@Component({
  selector: 'app-employee-list-page',
  standalone: true,
  imports: [EmployeeCardComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (facade.isLoading()) {
      <p>Carregando...</p>
    } @else {
      @for (employee of facade.employees(); track employee.id) {
        <app-employee-card [employee]="employee" />
      }
    }
  `,
})
export class EmployeeListPage implements OnInit {
  protected readonly facade = inject(EmployeeFacade);

  ngOnInit(): void {
    void this.facade.search('');
  }
}
```

## Checklist antes de finalizar

- [ ] Só conhece a Facade da própria feature — nunca Use Case/Repository diretamente ([architecture.rules.md](../rules/architecture.rules.md)).
- [ ] `OnPush`, `track` em todo `@for`.
- [ ] Referenciada como `loadComponent`/`loadChildren` lazy em `routes.ts` — ver [templates/feature.md](feature.md).
- [ ] Nome `XxxListPage`/`XxxDetailPage` conforme [naming.rules.md](../rules/naming.rules.md).
