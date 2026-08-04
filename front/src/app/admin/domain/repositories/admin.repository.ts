import { InjectionToken } from '@angular/core';

export interface CreateRoleInput {
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface CreateRoleResult {
  readonly roleId: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface CreateClientInput {
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface CreateClientResult {
  readonly id: string;
  readonly clientId: string;
  /** Retornado apenas nesta chamada — o backend guarda só o hash, nunca mais é recuperável. */
  readonly clientSecret: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface UserRoleItem {
  readonly id: string;
  readonly name: string;
}

export interface UserListItem {
  readonly id: string;
  readonly name: string;
  readonly email: string;
  readonly status: string;
  readonly isManuallyLocked: boolean;
  readonly lockReason: string | null;
  readonly twoFactorEnabled: boolean;
  readonly isEmailConfirmed: boolean;
  readonly createdAt: string;
  readonly lastLoginAt: string | null;
  readonly roles: readonly UserRoleItem[];
}

export interface ListUsersResult {
  readonly items: readonly UserListItem[];
  readonly totalCount: number;
  readonly page: number;
  readonly pageSize: number;
}

export interface RoleListItem {
  readonly id: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface ClientListItem {
  readonly id: string;
  readonly clientId: string;
  readonly name: string;
  readonly isActive: boolean;
  readonly createdAt: string;
  readonly permissionCodes: readonly string[];
}

export interface PermissionItem {
  readonly code: string;
  readonly description: string;
}

export interface AdminRepository {
  listUsers(search: string | null, page: number, pageSize: number): Promise<ListUsersResult>;
  lockUser(userId: string, reason: string): Promise<void>;
  unlockUser(userId: string): Promise<void>;
  listRoles(): Promise<readonly RoleListItem[]>;
  createRole(input: CreateRoleInput): Promise<CreateRoleResult>;
  assignRole(userId: string, roleId: string): Promise<void>;
  removeRole(userId: string, roleId: string): Promise<void>;
  listClients(): Promise<readonly ClientListItem[]>;
  createClient(input: CreateClientInput): Promise<CreateClientResult>;
  revokeClient(clientId: string): Promise<void>;
  reactivateClient(clientId: string): Promise<void>;
  listPermissions(): Promise<readonly PermissionItem[]>;
}

export const ADMIN_REPOSITORY = new InjectionToken<AdminRepository>('AdminRepository');
