import { InjectionToken } from '@angular/core';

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

export interface UserRoleDetail {
  readonly id: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

/** Detalhe completo de um usuário, usado pela tela de edição. */
export interface UserDetail {
  readonly id: string;
  readonly name: string;
  readonly email: string;
  readonly status: string;
  readonly isManuallyLocked: boolean;
  readonly lockReason: string | null;
  readonly lockedUntil: string | null;
  readonly failedLoginAttempts: number;
  readonly twoFactorEnabled: boolean;
  readonly isEmailConfirmed: boolean;
  readonly passwordExpiresAt: string;
  readonly isPasswordExpired: boolean;
  readonly hasActiveSession: boolean;
  readonly createdAt: string;
  readonly lastLoginAt: string | null;
  readonly roles: readonly UserRoleDetail[];
  readonly effectivePermissionCodes: readonly string[];
}

export interface CreateUserInput {
  readonly name: string;
  readonly email: string;
  /** Vazio pede ao backend que gere uma senha temporária e a devolva na resposta. */
  readonly password: string | null;
  readonly confirmEmail: boolean;
  readonly roleIds: readonly string[];
}

export interface CreateUserResult {
  readonly userId: string;
  readonly name: string;
  readonly email: string;
  readonly isEmailConfirmed: boolean;
  /** Só vem preenchida quando o backend gerou a senha — não é recuperável depois. */
  readonly generatedPassword: string | null;
  readonly roleNames: readonly string[];
}

export interface UpdateUserInput {
  readonly name: string;
  readonly email: string;
}

export interface UpdateUserResult {
  readonly userId: string;
  readonly name: string;
  readonly email: string;
  readonly emailChanged: boolean;
  readonly isEmailConfirmed: boolean;
}

export interface SetUserRolesResult {
  readonly userId: string;
  readonly roles: readonly UserRoleItem[];
  readonly effectivePermissionCodes: readonly string[];
}

export interface ResetUserPasswordInput {
  readonly newPassword: string | null;
  readonly requireChangeOnNextLogin: boolean;
}

export interface ResetUserPasswordResult {
  readonly userId: string;
  readonly generatedPassword: string | null;
  readonly passwordExpiresAt: string;
}

export interface CreateRoleInput {
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface CreateRoleResult {
  readonly roleId: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface UpdateRoleInput {
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface RoleListItem {
  readonly id: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface RolePermissionDetail {
  readonly code: string;
  readonly description: string;
}

export interface RoleDetail {
  readonly id: string;
  readonly name: string;
  /** O papel de administrador é protegido: o backend recusa renomeá-lo ou removê-lo. */
  readonly isProtected: boolean;
  readonly assignedUserCount: number;
  readonly permissions: readonly RolePermissionDetail[];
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

export interface UpdateClientInput {
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface UpdateClientResult {
  readonly id: string;
  readonly clientId: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface RotateClientSecretResult {
  readonly id: string;
  readonly clientId: string;
  /** Como na criação, só aparece nesta resposta. */
  readonly clientSecret: string;
  readonly name: string;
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
  /** Prefixo do código antes do ponto, calculado pelo backend, usado para agrupar na tela. */
  readonly group: string;
}

export interface AdminRepository {
  listUsers(
    search: string | null,
    roleId: string | null,
    page: number,
    pageSize: number,
  ): Promise<ListUsersResult>;
  getUser(userId: string): Promise<UserDetail>;
  createUser(input: CreateUserInput): Promise<CreateUserResult>;
  updateUser(userId: string, input: UpdateUserInput): Promise<UpdateUserResult>;
  deleteUser(userId: string): Promise<void>;
  setUserRoles(userId: string, roleIds: readonly string[]): Promise<SetUserRolesResult>;
  lockUser(userId: string, reason: string): Promise<void>;
  unlockUser(userId: string): Promise<void>;
  resetUserPassword(userId: string, input: ResetUserPasswordInput): Promise<ResetUserPasswordResult>;
  resendEmailConfirmation(userId: string): Promise<void>;
  confirmUserEmail(userId: string): Promise<void>;
  revokeUserSessions(userId: string): Promise<void>;
  disableUserTwoFactor(userId: string): Promise<void>;

  listRoles(): Promise<readonly RoleListItem[]>;
  getRole(roleId: string): Promise<RoleDetail>;
  createRole(input: CreateRoleInput): Promise<CreateRoleResult>;
  updateRole(roleId: string, input: UpdateRoleInput): Promise<CreateRoleResult>;
  deleteRole(roleId: string): Promise<void>;
  assignRole(userId: string, roleId: string): Promise<void>;
  removeRole(userId: string, roleId: string): Promise<void>;

  listClients(): Promise<readonly ClientListItem[]>;
  createClient(input: CreateClientInput): Promise<CreateClientResult>;
  updateClient(id: string, input: UpdateClientInput): Promise<UpdateClientResult>;
  deleteClient(id: string): Promise<void>;
  revokeClient(clientId: string): Promise<void>;
  reactivateClient(clientId: string): Promise<void>;
  rotateClientSecret(id: string): Promise<RotateClientSecretResult>;

  listPermissions(): Promise<readonly PermissionItem[]>;
}

export const ADMIN_REPOSITORY = new InjectionToken<AdminRepository>('AdminRepository');
