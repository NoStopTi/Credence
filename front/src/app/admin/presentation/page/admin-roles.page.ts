import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AdminFacade } from '../../application/facade/admin.facade';
import type { RoleListItem } from '../../domain/repositories/admin.repository';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AdminNavComponent } from '../components/admin-nav/admin-nav.component';
import {
  ADMIN_BADGE_NEUTRAL_CLASS,
  ADMIN_ERROR_CLASS,
  ADMIN_PAGE_CLASS,
  ADMIN_PRIMARY_BUTTON_CLASS,
  ADMIN_ROLES_LABELS,
  ADMIN_ROUTES_PATH,
  ADMIN_SMALL_BUTTON_CLASS,
  ADMIN_SMALL_DANGER_BUTTON_CLASS,
  ADMIN_SUCCESS_CLASS,
  ADMIN_TITLE_CLASS,
  PROTECTED_ROLE_NAME,
} from '../admin.constants';

@Component({
  selector: 'app-admin-roles-page',
  standalone: true,
  imports: [RouterLink, AdminNavComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './admin-roles.page.html',
})
export class AdminRolesPage implements OnInit {
  private readonly adminFacade = inject(AdminFacade);

  protected readonly isLoading = this.adminFacade.isLoading;

  protected readonly labels = ADMIN_ROLES_LABELS;
  protected readonly routes = ADMIN_ROUTES_PATH;
  protected readonly pageClass = ADMIN_PAGE_CLASS;
  protected readonly titleClass = ADMIN_TITLE_CLASS;
  protected readonly primaryButtonClass = ADMIN_PRIMARY_BUTTON_CLASS;
  protected readonly smallButtonClass = ADMIN_SMALL_BUTTON_CLASS;
  protected readonly smallDangerButtonClass = ADMIN_SMALL_DANGER_BUTTON_CLASS;
  protected readonly errorClass = ADMIN_ERROR_CLASS;
  protected readonly successClass = ADMIN_SUCCESS_CLASS;
  protected readonly neutralBadgeClass = ADMIN_BADGE_NEUTRAL_CLASS;

  protected readonly roles = signal<readonly RoleListItem[]>([]);
  protected readonly loadError = signal<string | null>(null);
  protected readonly rowError = signal<string | null>(null);
  protected readonly rowMessage = signal<string | null>(null);
  protected readonly pendingDeleteId = signal<string | null>(null);

  ngOnInit(): void {
    void this.reload();
  }

  protected roleLink(roleId: string): string {
    return this.routes.role(roleId);
  }

  /** O papel semeado com todas as permissões: o backend recusa renomeá-lo ou removê-lo. */
  protected isProtected(role: RoleListItem): boolean {
    return role.name === PROTECTED_ROLE_NAME;
  }

  protected requestDelete(roleId: string): void {
    this.rowError.set(null);
    this.rowMessage.set(null);
    this.pendingDeleteId.set(roleId);
  }

  protected cancelDelete(): void {
    this.pendingDeleteId.set(null);
  }

  protected async confirmDelete(roleId: string): Promise<void> {
    this.rowError.set(null);
    try {
      await this.adminFacade.deleteRole(roleId);
      this.pendingDeleteId.set(null);
      this.rowMessage.set(this.labels.deletedMessage);
      await this.reload();
    } catch (error) {
      this.pendingDeleteId.set(null);
      this.rowError.set(extractApiErrorMessage(error));
    }
  }

  private async reload(): Promise<void> {
    this.loadError.set(null);
    try {
      this.roles.set(await this.adminFacade.listRoles());
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }
}
