import { inject, Injectable, signal } from '@angular/core';
import type {
  ClientListItem,
  CreateClientInput,
  CreateClientResult,
  CreateRoleInput,
  CreateRoleResult,
  ListUsersResult,
  PermissionItem,
  RoleListItem,
} from '../../domain/repositories/admin.repository';
import { AssignRoleUseCase } from '../use-cases/assign-role.use-case';
import { CreateClientUseCase } from '../use-cases/create-client.use-case';
import { CreateRoleUseCase } from '../use-cases/create-role.use-case';
import { ListClientsUseCase } from '../use-cases/list-clients.use-case';
import { ListPermissionsUseCase } from '../use-cases/list-permissions.use-case';
import { ListRolesUseCase } from '../use-cases/list-roles.use-case';
import { ListUsersUseCase } from '../use-cases/list-users.use-case';
import { LockUserUseCase } from '../use-cases/lock-user.use-case';
import { ReactivateClientUseCase } from '../use-cases/reactivate-client.use-case';
import { RemoveRoleUseCase } from '../use-cases/remove-role.use-case';
import { RevokeClientUseCase } from '../use-cases/revoke-client.use-case';
import { UnlockUserUseCase } from '../use-cases/unlock-user.use-case';

@Injectable({ providedIn: 'root' })
export class AdminFacade {
  private readonly listUsersUseCase = inject(ListUsersUseCase);
  private readonly lockUserUseCase = inject(LockUserUseCase);
  private readonly unlockUserUseCase = inject(UnlockUserUseCase);
  private readonly listRolesUseCase = inject(ListRolesUseCase);
  private readonly createRoleUseCase = inject(CreateRoleUseCase);
  private readonly assignRoleUseCase = inject(AssignRoleUseCase);
  private readonly removeRoleUseCase = inject(RemoveRoleUseCase);
  private readonly listClientsUseCase = inject(ListClientsUseCase);
  private readonly createClientUseCase = inject(CreateClientUseCase);
  private readonly revokeClientUseCase = inject(RevokeClientUseCase);
  private readonly reactivateClientUseCase = inject(ReactivateClientUseCase);
  private readonly listPermissionsUseCase = inject(ListPermissionsUseCase);

  private readonly _isLoading = signal(false);
  readonly isLoading = this._isLoading.asReadonly();

  async listUsers(search: string | null, page: number, pageSize: number): Promise<ListUsersResult> {
    this._isLoading.set(true);
    try {
      return await this.listUsersUseCase.execute(search, page, pageSize);
    } finally {
      this._isLoading.set(false);
    }
  }

  async lockUser(userId: string, reason: string): Promise<void> {
    this._isLoading.set(true);
    try {
      await this.lockUserUseCase.execute(userId, reason);
    } finally {
      this._isLoading.set(false);
    }
  }

  async unlockUser(userId: string): Promise<void> {
    this._isLoading.set(true);
    try {
      await this.unlockUserUseCase.execute(userId);
    } finally {
      this._isLoading.set(false);
    }
  }

  async listRoles(): Promise<readonly RoleListItem[]> {
    this._isLoading.set(true);
    try {
      return await this.listRolesUseCase.execute();
    } finally {
      this._isLoading.set(false);
    }
  }

  async createRole(input: CreateRoleInput): Promise<CreateRoleResult> {
    this._isLoading.set(true);
    try {
      return await this.createRoleUseCase.execute(input);
    } finally {
      this._isLoading.set(false);
    }
  }

  async assignRole(userId: string, roleId: string): Promise<void> {
    this._isLoading.set(true);
    try {
      await this.assignRoleUseCase.execute(userId, roleId);
    } finally {
      this._isLoading.set(false);
    }
  }

  async removeRole(userId: string, roleId: string): Promise<void> {
    this._isLoading.set(true);
    try {
      await this.removeRoleUseCase.execute(userId, roleId);
    } finally {
      this._isLoading.set(false);
    }
  }

  async listClients(): Promise<readonly ClientListItem[]> {
    this._isLoading.set(true);
    try {
      return await this.listClientsUseCase.execute();
    } finally {
      this._isLoading.set(false);
    }
  }

  async createClient(input: CreateClientInput): Promise<CreateClientResult> {
    this._isLoading.set(true);
    try {
      return await this.createClientUseCase.execute(input);
    } finally {
      this._isLoading.set(false);
    }
  }

  async revokeClient(clientId: string): Promise<void> {
    this._isLoading.set(true);
    try {
      await this.revokeClientUseCase.execute(clientId);
    } finally {
      this._isLoading.set(false);
    }
  }

  async reactivateClient(clientId: string): Promise<void> {
    this._isLoading.set(true);
    try {
      await this.reactivateClientUseCase.execute(clientId);
    } finally {
      this._isLoading.set(false);
    }
  }

  async listPermissions(): Promise<readonly PermissionItem[]> {
    this._isLoading.set(true);
    try {
      return await this.listPermissionsUseCase.execute();
    } finally {
      this._isLoading.set(false);
    }
  }
}
