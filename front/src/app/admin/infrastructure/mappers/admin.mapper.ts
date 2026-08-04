import type {
  ClientListItem,
  CreateClientResult,
  CreateRoleResult,
  ListUsersResult,
  PermissionItem,
  RoleListItem,
} from '../../domain/repositories/admin.repository';
import type {
  ClientItemDto,
  CreateClientResponseDto,
  CreateRoleResponseDto,
  ListUsersResponseDto,
  PermissionItemDto,
  RoleItemDto,
} from '../dtos/admin.dto';

export function toCreateRoleResult(dto: CreateRoleResponseDto): CreateRoleResult {
  return {
    roleId: dto.roleId,
    name: dto.name,
    permissionCodes: dto.permissionCodes,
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

export function toRoleListItem(dto: RoleItemDto): RoleListItem {
  return { id: dto.id, name: dto.name, permissionCodes: dto.permissionCodes };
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
  return { code: dto.code, description: dto.description };
}
