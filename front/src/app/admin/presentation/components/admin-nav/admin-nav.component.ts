import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ADMIN_NAV_LABELS, ADMIN_ROUTES_PATH } from '../../admin.constants';

export type AdminSection = 'users' | 'roles' | 'clients';

/**
 * Navegação entre as três áreas de administração. Existe como componente porque as seis telas
 * de admin/ mostram exatamente a mesma barra — antes ela estava copiada em cada template.
 */
@Component({
  selector: 'app-admin-nav',
  standalone: true,
  imports: [RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <nav class="mt-4 flex gap-2 text-sm">
      <a [routerLink]="routes.users" [class]="linkClass('users')">{{ labels.users }}</a>
      <a [routerLink]="routes.roles" [class]="linkClass('roles')">{{ labels.roles }}</a>
      <a [routerLink]="routes.clients" [class]="linkClass('clients')">{{ labels.clients }}</a>
    </nav>
  `,
})
export class AdminNavComponent {
  readonly current = input.required<AdminSection>();

  protected readonly labels = ADMIN_NAV_LABELS;
  protected readonly routes = ADMIN_ROUTES_PATH;

  protected linkClass(section: AdminSection): string {
    return section === this.current()
      ? 'rounded-xl bg-bg-subtle px-3 py-2 font-medium text-text'
      : 'rounded-xl px-3 py-2 font-medium text-text-muted hover:bg-bg-subtle';
  }
}
