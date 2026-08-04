import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { form, FormField, required, submit } from '@angular/forms/signals';
import { AdminFacade } from '../../application/facade/admin.facade';
import type { ClientListItem, CreateClientResult, PermissionItem } from '../../domain/repositories/admin.repository';
import { extractApiErrorMessage } from '../../../shared/http/api-error';

@Component({
  selector: 'app-admin-clients-page',
  standalone: true,
  imports: [RouterLink, FormField],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './admin-clients.page.html',
})
export class AdminClientsPage implements OnInit {
  private readonly adminFacade = inject(AdminFacade);
  protected readonly isLoading = this.adminFacade.isLoading;

  protected readonly clients = signal<readonly ClientListItem[]>([]);
  protected readonly permissions = signal<readonly PermissionItem[]>([]);
  protected readonly loadError = signal<string | null>(null);
  protected readonly rowError = signal<string | null>(null);

  protected readonly createModel = signal({ name: '' });
  protected readonly createForm = form(this.createModel, (p) => {
    required(p.name, { message: 'Informe o nome do client.' });
  });
  protected readonly selectedPermissionCodes = signal<ReadonlySet<string>>(new Set());
  protected readonly createError = signal<string | null>(null);
  protected readonly createdClient = signal<CreateClientResult | null>(null);
  protected readonly copied = signal(false);

  ngOnInit(): void {
    void this.reload();
  }

  protected togglePermission(code: string): void {
    const current = new Set(this.selectedPermissionCodes());
    if (current.has(code)) current.delete(code);
    else current.add(code);
    this.selectedPermissionCodes.set(current);
  }

  protected isPermissionSelected(code: string): boolean {
    return this.selectedPermissionCodes().has(code);
  }

  protected onCreate(): void {
    submit(this.createForm, async () => {
      this.createError.set(null);
      this.createdClient.set(null);
      this.copied.set(false);

      const permissionCodes = [...this.selectedPermissionCodes()];
      if (permissionCodes.length === 0) {
        this.createError.set('Selecione ao menos uma permissão.');
        return;
      }

      try {
        const current = this.createModel();
        const result = await this.adminFacade.createClient({ name: current.name, permissionCodes });
        this.createdClient.set(result);
        this.createModel.set({ name: '' });
        this.selectedPermissionCodes.set(new Set());
        await this.reload();
      } catch (error) {
        this.createError.set(extractApiErrorMessage(error));
      }
    });
  }

  protected async copySecret(): Promise<void> {
    const client = this.createdClient();
    if (!client) return;
    await navigator.clipboard.writeText(client.clientSecret);
    this.copied.set(true);
  }

  protected async revoke(id: string): Promise<void> {
    this.rowError.set(null);
    try {
      await this.adminFacade.revokeClient(id);
      await this.reload();
    } catch (error) {
      this.rowError.set(extractApiErrorMessage(error));
    }
  }

  protected async reactivate(id: string): Promise<void> {
    this.rowError.set(null);
    try {
      await this.adminFacade.reactivateClient(id);
      await this.reload();
    } catch (error) {
      this.rowError.set(extractApiErrorMessage(error));
    }
  }

  private async reload(): Promise<void> {
    this.loadError.set(null);
    try {
      const [clients, permissions] = await Promise.all([
        this.adminFacade.listClients(),
        this.adminFacade.listPermissions(),
      ]);
      this.clients.set(clients);
      this.permissions.set(permissions);
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }
}
