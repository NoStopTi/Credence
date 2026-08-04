import { ChangeDetectionStrategy, Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { form, FormField, required, submit } from '@angular/forms/signals';
import { AdminFacade } from '../../application/facade/admin.facade';
import type { PermissionItem, RoleListItem, UserListItem } from '../../domain/repositories/admin.repository';
import { extractApiErrorMessage } from '../../../shared/http/api-error';

const USER_PICKER_PAGE_SIZE = 200;

@Component({
  selector: 'app-admin-roles-page',
  standalone: true,
  imports: [RouterLink, FormField],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './admin-roles.page.html',
})
export class AdminRolesPage implements OnInit {
  private readonly adminFacade = inject(AdminFacade);
  protected readonly isLoading = this.adminFacade.isLoading;

  protected readonly roles = signal<readonly RoleListItem[]>([]);
  protected readonly permissions = signal<readonly PermissionItem[]>([]);
  protected readonly users = signal<readonly UserListItem[]>([]);
  protected readonly loadError = signal<string | null>(null);

  // --- Criar role ---
  protected readonly createModel = signal({ name: '' });
  protected readonly createForm = form(this.createModel, (p) => {
    required(p.name, { message: 'Informe o nome da role.' });
  });
  protected readonly selectedPermissionCodes = signal<ReadonlySet<string>>(new Set());
  protected readonly createMessage = signal<string | null>(null);
  protected readonly createError = signal<string | null>(null);

  // --- Gerenciar papéis do usuário ---
  protected readonly selectedUserId = signal('');
  protected readonly roleToAssign = signal('');
  protected readonly manageMessage = signal<string | null>(null);
  protected readonly manageError = signal<string | null>(null);

  protected readonly selectedUser = computed(() =>
    this.users().find((u) => u.id === this.selectedUserId()) ?? null,
  );

  protected readonly availableRolesForSelectedUser = computed(() => {
    const user = this.selectedUser();
    if (!user) return this.roles();
    const assignedIds = new Set(user.roles.map((r) => r.id));
    return this.roles().filter((r) => !assignedIds.has(r.id));
  });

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
      this.createMessage.set(null);
      this.createError.set(null);

      const permissionCodes = [...this.selectedPermissionCodes()];
      if (permissionCodes.length === 0) {
        this.createError.set('Selecione ao menos uma permissão.');
        return;
      }

      try {
        const current = this.createModel();
        const result = await this.adminFacade.createRole({ name: current.name, permissionCodes });
        this.createMessage.set(`Role "${result.name}" criada com sucesso.`);
        this.createModel.set({ name: '' });
        this.selectedPermissionCodes.set(new Set());
        await this.reload();
      } catch (error) {
        this.createError.set(extractApiErrorMessage(error));
      }
    });
  }

  protected onSelectUser(event: Event): void {
    this.selectedUserId.set((event.target as HTMLSelectElement).value);
    this.roleToAssign.set('');
    this.manageMessage.set(null);
    this.manageError.set(null);
  }

  protected onSelectRoleToAssign(event: Event): void {
    this.roleToAssign.set((event.target as HTMLSelectElement).value);
  }

  protected async assignSelectedRole(): Promise<void> {
    const userId = this.selectedUserId();
    const roleId = this.roleToAssign();
    if (!userId || !roleId) return;

    this.manageMessage.set(null);
    this.manageError.set(null);
    try {
      await this.adminFacade.assignRole(userId, roleId);
      this.manageMessage.set('Role atribuída ao usuário com sucesso.');
      this.roleToAssign.set('');
      await this.reload();
    } catch (error) {
      this.manageError.set(extractApiErrorMessage(error));
    }
  }

  protected async removeRoleFromSelectedUser(roleId: string): Promise<void> {
    const userId = this.selectedUserId();
    if (!userId) return;

    this.manageMessage.set(null);
    this.manageError.set(null);
    try {
      await this.adminFacade.removeRole(userId, roleId);
      this.manageMessage.set('Role removida do usuário com sucesso.');
      await this.reload();
    } catch (error) {
      this.manageError.set(extractApiErrorMessage(error));
    }
  }

  private async reload(): Promise<void> {
    this.loadError.set(null);
    try {
      const [roles, permissions, usersResult] = await Promise.all([
        this.adminFacade.listRoles(),
        this.adminFacade.listPermissions(),
        this.adminFacade.listUsers(null, 1, USER_PICKER_PAGE_SIZE),
      ]);
      this.roles.set(roles);
      this.permissions.set(permissions);
      this.users.set(usersResult.items);
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }
}
