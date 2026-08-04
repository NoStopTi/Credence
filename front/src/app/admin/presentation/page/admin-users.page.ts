import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AdminFacade } from '../../application/facade/admin.facade';
import type { UserListItem } from '../../domain/repositories/admin.repository';
import { extractApiErrorMessage } from '../../../shared/http/api-error';

const PAGE_SIZE = 20;

const STATUS_LABELS: Record<string, string> = {
  Active: 'Ativo',
  TemporarilyLocked: 'Bloqueado temporariamente',
  PermanentlyLocked: 'Bloqueado',
};

@Component({
  selector: 'app-admin-users-page',
  standalone: true,
  imports: [RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './admin-users.page.html',
})
export class AdminUsersPage implements OnInit {
  private readonly adminFacade = inject(AdminFacade);

  protected readonly isLoading = this.adminFacade.isLoading;

  protected readonly users = signal<readonly UserListItem[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly page = signal(1);
  protected readonly pageSize = PAGE_SIZE;
  protected readonly searchTerm = signal('');
  protected readonly loadError = signal<string | null>(null);

  protected readonly lockingUserId = signal<string | null>(null);
  protected readonly lockReason = signal('');
  protected readonly rowError = signal<string | null>(null);

  ngOnInit(): void {
    void this.reload();
  }

  protected statusLabel(status: string): string {
    return STATUS_LABELS[status] ?? status;
  }

  protected statusBadgeClass(status: string): string {
    return status === 'Active'
      ? 'rounded-full bg-success/10 px-2 py-1 text-xs font-medium text-success'
      : 'rounded-full bg-error/10 px-2 py-1 text-xs font-medium text-error';
  }

  protected get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalCount() / this.pageSize));
  }

  protected onSearchInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.searchTerm.set(value);
    this.page.set(1);
    void this.reload();
  }

  protected previousPage(): void {
    if (this.page() <= 1) return;
    this.page.set(this.page() - 1);
    void this.reload();
  }

  protected nextPage(): void {
    if (this.page() >= this.totalPages) return;
    this.page.set(this.page() + 1);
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

  protected async confirmLock(userId: string): Promise<void> {
    const reason = this.lockReason().trim();
    if (!reason) {
      this.rowError.set('Informe o motivo do bloqueio.');
      return;
    }
    this.rowError.set(null);
    try {
      await this.adminFacade.lockUser(userId, reason);
      this.lockingUserId.set(null);
      this.lockReason.set('');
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

  private async reload(): Promise<void> {
    this.loadError.set(null);
    try {
      const result = await this.adminFacade.listUsers(this.searchTerm() || null, this.page(), this.pageSize);
      this.users.set(result.items);
      this.totalCount.set(result.totalCount);
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }
}
