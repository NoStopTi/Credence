import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AdminFacade } from '../../application/facade/admin.facade';
import type { ClientListItem } from '../../domain/repositories/admin.repository';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AdminNavComponent } from '../components/admin-nav/admin-nav.component';
import {
  ADMIN_BADGE_ERROR_CLASS,
  ADMIN_BADGE_OK_CLASS,
  ADMIN_CLIENTS_LABELS,
  ADMIN_ERROR_CLASS,
  ADMIN_PAGE_CLASS,
  ADMIN_PRIMARY_BUTTON_CLASS,
  ADMIN_ROUTES_PATH,
  ADMIN_SECRET_CLASS,
  ADMIN_SMALL_BUTTON_CLASS,
  ADMIN_SMALL_DANGER_BUTTON_CLASS,
  ADMIN_SUCCESS_CLASS,
  ADMIN_TITLE_CLASS,
} from '../admin.constants';

/** Confirmação em dois passos, por linha da tabela. */
type PendingAction = 'delete' | 'rotate';

@Component({
  selector: 'app-admin-clients-page',
  standalone: true,
  imports: [RouterLink, AdminNavComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './admin-clients.page.html',
})
export class AdminClientsPage implements OnInit {
  private readonly adminFacade = inject(AdminFacade);

  protected readonly isLoading = this.adminFacade.isLoading;

  protected readonly labels = ADMIN_CLIENTS_LABELS;
  protected readonly routes = ADMIN_ROUTES_PATH;
  protected readonly pageClass = ADMIN_PAGE_CLASS;
  protected readonly titleClass = ADMIN_TITLE_CLASS;
  protected readonly primaryButtonClass = ADMIN_PRIMARY_BUTTON_CLASS;
  protected readonly smallButtonClass = ADMIN_SMALL_BUTTON_CLASS;
  protected readonly smallDangerButtonClass = ADMIN_SMALL_DANGER_BUTTON_CLASS;
  protected readonly errorClass = ADMIN_ERROR_CLASS;
  protected readonly successClass = ADMIN_SUCCESS_CLASS;
  protected readonly okBadgeClass = ADMIN_BADGE_OK_CLASS;
  protected readonly errorBadgeClass = ADMIN_BADGE_ERROR_CLASS;
  protected readonly secretClass = ADMIN_SECRET_CLASS;

  protected readonly clients = signal<readonly ClientListItem[]>([]);
  protected readonly loadError = signal<string | null>(null);
  protected readonly rowError = signal<string | null>(null);
  protected readonly rowMessage = signal<string | null>(null);
  protected readonly rotatedSecret = signal<string | null>(null);

  protected readonly pendingActionId = signal<string | null>(null);
  protected readonly pendingAction = signal<PendingAction | null>(null);

  ngOnInit(): void {
    void this.reload();
  }

  protected clientLink(id: string): string {
    return this.routes.client(id);
  }

  protected confirmationMessage(): string {
    return this.pendingAction() === 'delete' ? this.labels.deleteConfirm : this.labels.rotateConfirm;
  }

  protected requestAction(clientId: string, action: PendingAction): void {
    this.rowError.set(null);
    this.rowMessage.set(null);
    this.rotatedSecret.set(null);
    this.pendingActionId.set(clientId);
    this.pendingAction.set(action);
  }

  protected cancelAction(): void {
    this.pendingActionId.set(null);
    this.pendingAction.set(null);
  }

  protected async confirmAction(clientId: string): Promise<void> {
    const action = this.pendingAction();
    this.cancelAction();

    if (action === 'delete') {
      await this.run(async () => {
        await this.adminFacade.deleteClient(clientId);
        return this.labels.deletedMessage;
      });
      return;
    }

    if (action === 'rotate') {
      await this.run(async () => {
        const result = await this.adminFacade.rotateClientSecret(clientId);
        this.rotatedSecret.set(result.clientSecret);
        return this.labels.rotatedMessage;
      });
    }
  }

  protected async revoke(clientId: string): Promise<void> {
    await this.run(async () => {
      await this.adminFacade.revokeClient(clientId);
      return this.labels.revokedMessage;
    });
  }

  protected async reactivate(clientId: string): Promise<void> {
    await this.run(async () => {
      await this.adminFacade.reactivateClient(clientId);
      return this.labels.reactivatedMessage;
    });
  }

  private async run(action: () => Promise<string>): Promise<void> {
    this.rowError.set(null);
    this.rowMessage.set(null);
    try {
      this.rowMessage.set(await action());
      await this.reload();
    } catch (error) {
      this.rowError.set(extractApiErrorMessage(error));
    }
  }

  private async reload(): Promise<void> {
    this.loadError.set(null);
    try {
      this.clients.set(await this.adminFacade.listClients());
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }
}
