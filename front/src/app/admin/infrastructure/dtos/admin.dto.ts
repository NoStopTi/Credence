export interface CreateRoleRequestDto {
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface CreateRoleResponseDto {
  readonly roleId: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface CreateClientRequestDto {
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface CreateClientResponseDto {
  readonly id: string;
  readonly clientId: string;
  readonly clientSecret: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface UserRoleItemDto {
  readonly id: string;
  readonly name: string;
}

export interface UserListItemDto {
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
  readonly roles: readonly UserRoleItemDto[];
}

export interface ListUsersResponseDto {
  readonly items: readonly UserListItemDto[];
  readonly totalCount: number;
  readonly page: number;
  readonly pageSize: number;
}

export interface RoleItemDto {
  readonly id: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface ListRolesResponseDto {
  readonly items: readonly RoleItemDto[];
}

export interface ClientItemDto {
  readonly id: string;
  readonly clientId: string;
  readonly name: string;
  readonly isActive: boolean;
  readonly createdAt: string;
  readonly permissionCodes: readonly string[];
}

export interface ListClientsResponseDto {
  readonly items: readonly ClientItemDto[];
}

export interface PermissionItemDto {
  readonly code: string;
  readonly description: string;
}

export interface ListPermissionsResponseDto {
  readonly items: readonly PermissionItemDto[];
}
