import type {
  ClientListItem,
  CreateClientResult,
  CreateRoleResult,
  CreateUserResult,
  ListUsersResult,
  PermissionItem,
  ResetUserPasswordResult,
  RoleDetail,
  RoleListItem,
  RotateClientSecretResult,
  SetUserRolesResult,
  UpdateClientResult,
  UpdateUserResult,
  UserDetail,
} from '../../domain/repositories/admin.repository';
import type {
  ClientItemDto,
  CreateClientResponseDto,
  CreateRoleResponseDto,
  CreateUserResponseDto,
  ListUsersResponseDto,
  PermissionItemDto,
  ResetUserPasswordResponseDto,
  RoleDetailResponseDto,
  RoleItemDto,
  RotateClientSecretResponseDto,
  SetUserRolesResponseDto,
  UpdateClientResponseDto,
  UpdateUserResponseDto,
  UserDetailResponseDto,
} from '../dtos/admin.dto';

export function toListUsersResult(dto: ListUsersResponseDto): ListUsersResult {
  return {
    items: dto.items.map((item) => ({
      id: item.id,
      name: item.name,
      email: item.email,
      status: item.status,
      isManuallyLocked: item.isManuallyLocked,
      lockReason: item.lockReason,
      twoFactorEnabled: item.twoFactorEnabled,
      isEmailConfirmed: item.isEmailConfirmed,
      createdAt: item.createdAt,
      lastLoginAt: item.lastLoginAt,
      roles: item.roles.map((role) => ({ id: role.id, name: role.name })),
    })),
    totalCount: dto.totalCount,
    page: dto.page,
    pageSize: dto.pageSize,
  };
}

export function toUserDetail(dto: UserDetailResponseDto): UserDetail {
  return {
    id: dto.id,
    name: dto.name,
    email: dto.email,
    status: dto.status,
    isManuallyLocked: dto.isManuallyLocked,
    lockReason: dto.lockReason,
    lockedUntil: dto.lockedUntil,
    failedLoginAttempts: dto.failedLoginAttempts,
    twoFactorEnabled: dto.twoFactorEnabled,
    isEmailConfirmed: dto.isEmailConfirmed,
    passwordExpiresAt: dto.passwordExpiresAt,
    isPasswordExpired: dto.isPasswordExpired,
    hasActiveSession: dto.hasActiveSession,
    createdAt: dto.createdAt,
    lastLoginAt: dto.lastLoginAt,
    roles: dto.roles.map((role) => ({
      id: role.id,
      name: role.name,
      permissionCodes: role.permissionCodes,
    })),
    effectivePermissionCodes: dto.effectivePermissionCodes,
  };
}

export function toCreateUserResult(dto: CreateUserResponseDto): CreateUserResult {
  return {
    userId: dto.userId,
    name: dto.name,
    email: dto.email,
    isEmailConfirmed: dto.isEmailConfirmed,
    generatedPassword: dto.generatedPassword,
    roleNames: dto.roleNames,
  };
}

export function toUpdateUserResult(dto: UpdateUserResponseDto): UpdateUserResult {
  return {
    userId: dto.userId,
    name: dto.name,
    email: dto.email,
    emailChanged: dto.emailChanged,
    isEmailConfirmed: dto.isEmailConfirmed,
  };
}

export function toSetUserRolesResult(dto: SetUserRolesResponseDto): SetUserRolesResult {
  return {
    userId: dto.userId,
    roles: dto.roles.map((role) => ({ id: role.id, name: role.name })),
    effectivePermissionCodes: dto.effectivePermissionCodes,
  };
}

export function toResetUserPasswordResult(
  dto: ResetUserPasswordResponseDto,
): ResetUserPasswordResult {
  return {
    userId: dto.userId,
    generatedPassword: dto.generatedPassword,
    passwordExpiresAt: dto.passwordExpiresAt,
  };
}

export function toCreateRoleResult(dto: CreateRoleResponseDto): CreateRoleResult {
  return {
    roleId: dto.roleId,
    name: dto.name,
    permissionCodes: dto.permissionCodes,
  };
}

export function toRoleListItem(dto: RoleItemDto): RoleListItem {
  return { id: dto.id, name: dto.name, permissionCodes: dto.permissionCodes };
}

export function toRoleDetail(dto: RoleDetailResponseDto): RoleDetail {
  return {
    id: dto.id,
    name: dto.name,
    isProtected: dto.isProtected,
    assignedUserCount: dto.assignedUserCount,
    permissions: dto.permissions.map((permission) => ({
      code: permission.code,
      description: permission.description,
    })),
  };
}

export function toCreateClientResult(dto: CreateClientResponseDto): CreateClientResult {
  return {
    id: dto.id,
    clientId: dto.clientId,
    clientSecret: dto.clientSecret,
    name: dto.name,
    permissionCodes: dto.permissionCodes,
  };
}

export function toUpdateClientResult(dto: UpdateClientResponseDto): UpdateClientResult {
  return {
    id: dto.id,
    clientId: dto.clientId,
    name: dto.name,
    permissionCodes: dto.permissionCodes,
  };
}

export function toRotateClientSecretResult(
  dto: RotateClientSecretResponseDto,
): RotateClientSecretResult {
  return {
    id: dto.id,
    clientId: dto.clientId,
    clientSecret: dto.clientSecret,
    name: dto.name,
  };
}

export function toClientListItem(dto: ClientItemDto): ClientListItem {
  return {
    id: dto.id,
    clientId: dto.clientId,
    name: dto.name,
    isActive: dto.isActive,
    createdAt: dto.createdAt,
    permissionCodes: dto.permissionCodes,
  };
}

export function toPermissionItem(dto: PermissionItemDto): PermissionItem {
  return { code: dto.code, description: dto.description, group: dto.group };
}
