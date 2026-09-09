import { ChangeDetectionStrategy, Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AdminFacade } from '../../application/facade/admin.facade';
import type { RoleListItem, UserListItem } from '../../domain/repositories/admin.repository';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AdminNavComponent } from '../components/admin-nav/admin-nav.component';
import {
  ADMIN_BADGE_ERROR_CLASS,
  ADMIN_BADGE_NEUTRAL_CLASS,
  ADMIN_BADGE_OK_CLASS,
  ADMIN_ERROR_CLASS,
  ADMIN_INPUT_CLASS,
  ADMIN_PAGE_CLASS,
  ADMIN_PAGE_SIZE,
  ADMIN_PRIMARY_BUTTON_CLASS,
  ADMIN_ROUTES_PATH,
  ADMIN_SECONDARY_BUTTON_CLASS,
  ADMIN_SMALL_BUTTON_CLASS,
  ADMIN_SMALL_DANGER_BUTTON_CLASS,
  ADMIN_TITLE_CLASS,
  ADMIN_USERS_LABELS,
  USER_STATUS,
  USER_STATUS_LABELS,
} from '../admin.constants';

@Component({
  selector: 'app-admin-users-page',
  standalone: true,
  imports: [RouterLink, AdminNavComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './admin-users.page.html',
})
export class AdminUsersPage implements OnInit {
  private readonly adminFacade = inject(AdminFacade);

  protected readonly isLoading = this.adminFacade.isLoading;

  protected readonly labels = ADMIN_USERS_LABELS;
  protected readonly routes = ADMIN_ROUTES_PATH;
  protected readonly pageClass = ADMIN_PAGE_CLASS;
  protected readonly titleClass = ADMIN_TITLE_CLASS;
  protected readonly inputClass = ADMIN_INPUT_CLASS;
  protected readonly primaryButtonClass = ADMIN_PRIMARY_BUTTON_CLASS;
  protected readonly secondaryButtonClass = ADMIN_SECONDARY_BUTTON_CLASS;
  protected readonly smallButtonClass = ADMIN_SMALL_BUTTON_CLASS;
  protected readonly smallDangerButtonClass = ADMIN_SMALL_DANGER_BUTTON_CLASS;
  protected readonly errorClass = ADMIN_ERROR_CLASS;
  protected readonly neutralBadgeClass = ADMIN_BADGE_NEUTRAL_CLASS;

  protected readonly users = signal<readonly UserListItem[]>([]);
  protected readonly roles = signal<readonly RoleListItem[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly page = signal(1);
  protected readonly pageSize = ADMIN_PAGE_SIZE;
  protected readonly searchTerm = signal('');
  protected readonly roleFilter = signal('');
  protected readonly loadError = signal<string | null>(null);

  protected readonly lockingUserId = signal<string | null>(null);
  protected readonly lockReason = signal('');
  protected readonly rowError = signal<string | null>(null);

  protected readonly totalPages = computed(() =>
    Math.max(1, Math.ceil(this.totalCount() / this.pageSize)),
  );

  ngOnInit(): void {
    void this.loadRoles();
    void this.reload();
  }

  protected userLink(userId: string): string {
    return this.routes.user(userId);
  }

  protected statusLabel(status: string): string {
    return USER_STATUS_LABELS[status] ?? status;
  }

  protected statusBadgeClass(status: string): string {
    return status === USER_STATUS.active ? ADMIN_BADGE_OK_CLASS : ADMIN_BADGE_ERROR_CLASS;
  }

  protected isActive(user: UserListItem): boolean {
    return user.status === USER_STATUS.active;
  }

  protected onSearchInput(event: Event): void {
    this.searchTerm.set((event.target as HTMLInputElement).value);
    this.page.set(1);
    void this.reload();
  }

  protected onRoleFilterChange(event: Event): void {
    this.roleFilter.set((event.target as HTMLSelectElement).value);
    this.page.set(1);
    void this.reload();
  }

  protected previousPage(): void {
    if (this.page() <= 1) return;
    this.page.update((current) => current - 1);
    void this.reload();
  }

  protected nextPage(): void {
    if (this.page() >= this.totalPages()) return;
    this.page.update((current) => current + 1);
    void this.reload();
  }

  protected startLock(userId: string): void {
    this.rowError.set(null);
    this.lockingUserId.set(userId);
    this.lockReason.set('');
  }

  protected cancelLock(): void {
    this.lockingUserId.set(null);
    this.lockReason.set('');
  }

  protected onLockReasonInput(event: Event): void {
    this.lockReason.set((event.target as HTMLInputElement).value);
  }

  protected async confirmLock(userId: string): Promise<void> {
    const reason = this.lockReason().trim();
    if (!reason) {
      this.rowError.set(this.labels.lockReasonRequired);
      return;
    }

    this.rowError.set(null);
    try {
      await this.adminFacade.lockUser(userId, reason);
      this.cancelLock();
      await this.reload();
    } catch (error) {
      this.rowError.set(extractApiErrorMessage(error));
    }
  }

  protected async unlock(userId: string): Promise<void> {
    this.rowError.set(null);
    try {
      await this.adminFacade.unlockUser(userId);
      await this.reload();
    } catch (error) {
      this.rowError.set(extractApiErrorMessage(error));
    }
  }

  private async loadRoles(): Promise<void> {
    try {
      this.roles.set(await this.adminFacade.listRoles());
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }

  private async reload(): Promise<void> {
    this.loadError.set(null);
    try {
      const result = await this.adminFacade.listUsers(
        this.searchTerm() || null,
        this.roleFilter() || null,
        this.page(),
        this.pageSize,
      );
      this.users.set(result.items);
      this.totalCount.set(result.totalCount);
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }
}
