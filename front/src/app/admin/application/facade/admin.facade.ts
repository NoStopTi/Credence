import { inject, Injectable, signal } from '@angular/core';
import type {
  ClientListItem,
  CreateClientInput,
  CreateClientResult,
  CreateRoleInput,
  CreateRoleResult,
  CreateUserInput,
  CreateUserResult,
  ListUsersResult,
  PermissionItem,
  ResetUserPasswordInput,
  ResetUserPasswordResult,
  RoleDetail,
  RoleListItem,
  RotateClientSecretResult,
  SetUserRolesResult,
  UpdateClientInput,
  UpdateClientResult,
  UpdateRoleInput,
  UpdateUserInput,
  UpdateUserResult,
  UserDetail,
} from '../../domain/repositories/admin.repository';
import { AssignRoleUseCase } from '../use-cases/assign-role.use-case';
import { ConfirmUserEmailUseCase } from '../use-cases/confirm-user-email.use-case';
import { CreateClientUseCase } from '../use-cases/create-client.use-case';
import { CreateRoleUseCase } from '../use-cases/create-role.use-case';
import { CreateUserUseCase } from '../use-cases/create-user.use-case';
import { DeleteClientUseCase } from '../use-cases/delete-client.use-case';
import { DeleteRoleUseCase } from '../use-cases/delete-role.use-case';
import { DeleteUserUseCase } from '../use-cases/delete-user.use-case';
import { DisableUserTwoFactorUseCase } from '../use-cases/disable-user-two-factor.use-case';
import { GetRoleUseCase } from '../use-cases/get-role.use-case';
import { GetUserUseCase } from '../use-cases/get-user.use-case';
import { ListClientsUseCase } from '../use-cases/list-clients.use-case';
import { ListPermissionsUseCase } from '../use-cases/list-permissions.use-case';
import { ListRolesUseCase } from '../use-cases/list-roles.use-case';
import { ListUsersUseCase } from '../use-cases/list-users.use-case';
import { LockUserUseCase } from '../use-cases/lock-user.use-case';
import { ReactivateClientUseCase } from '../use-cases/reactivate-client.use-case';
import { RemoveRoleUseCase } from '../use-cases/remove-role.use-case';
import { ResendEmailConfirmationUseCase } from '../use-cases/resend-email-confirmation.use-case';
import { ResetUserPasswordUseCase } from '../use-cases/reset-user-password.use-case';
import { RevokeClientUseCase } from '../use-cases/revoke-client.use-case';
import { RevokeUserSessionsUseCase } from '../use-cases/revoke-user-sessions.use-case';
import { RotateClientSecretUseCase } from '../use-cases/rotate-client-secret.use-case';
import { SetUserRolesUseCase } from '../use-cases/set-user-roles.use-case';
import { UnlockUserUseCase } from '../use-cases/unlock-user.use-case';
import { UpdateClientUseCase } from '../use-cases/update-client.use-case';
import { UpdateRoleUseCase } from '../use-cases/update-role.use-case';
import { UpdateUserUseCase } from '../use-cases/update-user.use-case';

/**
 * Ponto de entrada da Presentation de admin/. Cada método envolve o use case correspondente
 * no mesmo controle de `isLoading`, para que as telas não precisem gerenciar esse estado uma
 * a uma nem conhecer os use cases individualmente.
 */
@Injectable({ providedIn: 'root' })
export class AdminFacade {
  private readonly listUsersUseCase = inject(ListUsersUseCase);
  private readonly getUserUseCase = inject(GetUserUseCase);
  private readonly createUserUseCase = inject(CreateUserUseCase);
  private readonly updateUserUseCase = inject(UpdateUserUseCase);
  private readonly deleteUserUseCase = inject(DeleteUserUseCase);
  private readonly setUserRolesUseCase = inject(SetUserRolesUseCase);
  private readonly lockUserUseCase = inject(LockUserUseCase);
  private readonly unlockUserUseCase = inject(UnlockUserUseCase);
  private readonly resetUserPasswordUseCase = inject(ResetUserPasswordUseCase);
  private readonly resendEmailConfirmationUseCase = inject(ResendEmailConfirmationUseCase);
  private readonly confirmUserEmailUseCase = inject(ConfirmUserEmailUseCase);
  private readonly revokeUserSessionsUseCase = inject(RevokeUserSessionsUseCase);
  private readonly disableUserTwoFactorUseCase = inject(DisableUserTwoFactorUseCase);
  private readonly listRolesUseCase = inject(ListRolesUseCase);
  private readonly getRoleUseCase = inject(GetRoleUseCase);
  private readonly createRoleUseCase = inject(CreateRoleUseCase);
  private readonly updateRoleUseCase = inject(UpdateRoleUseCase);
  private readonly deleteRoleUseCase = inject(DeleteRoleUseCase);
  private readonly assignRoleUseCase = inject(AssignRoleUseCase);
  private readonly removeRoleUseCase = inject(RemoveRoleUseCase);
  private readonly listClientsUseCase = inject(ListClientsUseCase);
  private readonly createClientUseCase = inject(CreateClientUseCase);
  private readonly updateClientUseCase = inject(UpdateClientUseCase);
  private readonly deleteClientUseCase = inject(DeleteClientUseCase);
  private readonly revokeClientUseCase = inject(RevokeClientUseCase);
  private readonly reactivateClientUseCase = inject(ReactivateClientUseCase);
  private readonly rotateClientSecretUseCase = inject(RotateClientSecretUseCase);
  private readonly listPermissionsUseCase = inject(ListPermissionsUseCase);

  private readonly _isLoading = signal(false);
  readonly isLoading = this._isLoading.asReadonly();

  // --- Usuários ---

  listUsers(
    search: string | null,
    roleId: string | null,
    page: number,
    pageSize: number,
  ): Promise<ListUsersResult> {
    return this.track(() => this.listUsersUseCase.execute(search, roleId, page, pageSize));
  }

  getUser(userId: string): Promise<UserDetail> {
    return this.track(() => this.getUserUseCase.execute(userId));
  }

  createUser(input: CreateUserInput): Promise<CreateUserResult> {
    return this.track(() => this.createUserUseCase.execute(input));
  }

  updateUser(userId: string, input: UpdateUserInput): Promise<UpdateUserResult> {
    return this.track(() => this.updateUserUseCase.execute(userId, input));
  }

  deleteUser(userId: string): Promise<void> {
    return this.track(() => this.deleteUserUseCase.execute(userId));
  }

  setUserRoles(userId: string, roleIds: readonly string[]): Promise<SetUserRolesResult> {
    return this.track(() => this.setUserRolesUseCase.execute(userId, roleIds));
  }

  lockUser(userId: string, reason: string): Promise<void> {
    return this.track(() => this.lockUserUseCase.execute(userId, reason));
  }

  unlockUser(userId: string): Promise<void> {
    return this.track(() => this.unlockUserUseCase.execute(userId));
  }

  resetUserPassword(
    userId: string,
    input: ResetUserPasswordInput,
  ): Promise<ResetUserPasswordResult> {
    return this.track(() => this.resetUserPasswordUseCase.execute(userId, input));
  }

  resendEmailConfirmation(userId: string): Promise<void> {
    return this.track(() => this.resendEmailConfirmationUseCase.execute(userId));
  }

  confirmUserEmail(userId: string): Promise<void> {
    return this.track(() => this.confirmUserEmailUseCase.execute(userId));
  }

  revokeUserSessions(userId: string): Promise<void> {
    return this.track(() => this.revokeUserSessionsUseCase.execute(userId));
  }

  disableUserTwoFactor(userId: string): Promise<void> {
    return this.track(() => this.disableUserTwoFactorUseCase.execute(userId));
  }

  // --- Papéis ---

  listRoles(): Promise<readonly RoleListItem[]> {
    return this.track(() => this.listRolesUseCase.execute());
  }

  getRole(roleId: string): Promise<RoleDetail> {
    return this.track(() => this.getRoleUseCase.execute(roleId));
  }

  createRole(input: CreateRoleInput): Promise<CreateRoleResult> {
    return this.track(() => this.createRoleUseCase.execute(input));
  }

  updateRole(roleId: string, input: UpdateRoleInput): Promise<CreateRoleResult> {
    return this.track(() => this.updateRoleUseCase.execute(roleId, input));
  }

  deleteRole(roleId: string): Promise<void> {
    return this.track(() => this.deleteRoleUseCase.execute(roleId));
  }

  assignRole(userId: string, roleId: string): Promise<void> {
    return this.track(() => this.assignRoleUseCase.execute(userId, roleId));
  }

  removeRole(userId: string, roleId: string): Promise<void> {
    return this.track(() => this.removeRoleUseCase.execute(userId, roleId));
  }

  // --- Clients machine-to-machine ---

  listClients(): Promise<readonly ClientListItem[]> {
    return this.track(() => this.listClientsUseCase.execute());
  }

  createClient(input: CreateClientInput): Promise<CreateClientResult> {
    return this.track(() => this.createClientUseCase.execute(input));
  }

  updateClient(id: string, input: UpdateClientInput): Promise<UpdateClientResult> {
    return this.track(() => this.updateClientUseCase.execute(id, input));
  }

  deleteClient(id: string): Promise<void> {
    return this.track(() => this.deleteClientUseCase.execute(id));
  }

  revokeClient(clientId: string): Promise<void> {
    return this.track(() => this.revokeClientUseCase.execute(clientId));
  }

  reactivateClient(clientId: string): Promise<void> {
    return this.track(() => this.reactivateClientUseCase.execute(clientId));
  }

  rotateClientSecret(id: string): Promise<RotateClientSecretResult> {
    return this.track(() => this.rotateClientSecretUseCase.execute(id));
  }

  // --- Catálogo de permissões ---

  listPermissions(): Promise<readonly PermissionItem[]> {
    return this.track(() => this.listPermissionsUseCase.execute());
  }

  private async track<T>(operation: () => Promise<T>): Promise<T> {
    this._isLoading.set(true);
    try {
      return await operation();
    } finally {
      this._isLoading.set(false);
    }
  }
}
