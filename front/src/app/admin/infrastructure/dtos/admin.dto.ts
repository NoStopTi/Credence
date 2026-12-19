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

export interface UserRoleDetailDto {
  readonly id: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface UserDetailResponseDto {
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
  readonly roles: readonly UserRoleDetailDto[];
  readonly effectivePermissionCodes: readonly string[];
}

export interface CreateUserRequestDto {
  readonly name: string;
  readonly email: string;
  readonly password: string | null;
  readonly confirmEmail: boolean;
  readonly roleIds: readonly string[];
}

export interface CreateUserResponseDto {
  readonly userId: string;
  readonly name: string;
  readonly email: string;
  readonly isEmailConfirmed: boolean;
  readonly generatedPassword: string | null;
  readonly roleNames: readonly string[];
}

export interface UpdateUserRequestDto {
  readonly name: string;
  readonly email: string;
}

export interface UpdateUserResponseDto {
  readonly userId: string;
  readonly name: string;
  readonly email: string;
  readonly emailChanged: boolean;
  readonly isEmailConfirmed: boolean;
}

export interface SetUserRolesRequestDto {
  readonly roleIds: readonly string[];
}

export interface SetUserRolesResponseDto {
  readonly userId: string;
  readonly roles: readonly UserRoleItemDto[];
  readonly effectivePermissionCodes: readonly string[];
}

export interface ResetUserPasswordRequestDto {
  readonly newPassword: string | null;
  readonly requireChangeOnNextLogin: boolean;
}

export interface ResetUserPasswordResponseDto {
  readonly userId: string;
  readonly generatedPassword: string | null;
  readonly passwordExpiresAt: string;
}

export interface CreateRoleRequestDto {
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface CreateRoleResponseDto {
  readonly roleId: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface UpdateRoleRequestDto {
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface RoleItemDto {
  readonly id: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface ListRolesResponseDto {
  readonly items: readonly RoleItemDto[];
}

export interface RolePermissionDetailDto {
  readonly code: string;
  readonly description: string;
}

export interface RoleDetailResponseDto {
  readonly id: string;
  readonly name: string;
  readonly isProtected: boolean;
  readonly assignedUserCount: number;
  readonly permissions: readonly RolePermissionDetailDto[];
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

export interface UpdateClientRequestDto {
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface UpdateClientResponseDto {
  readonly id: string;
  readonly clientId: string;
  readonly name: string;
  readonly permissionCodes: readonly string[];
}

export interface RotateClientSecretResponseDto {
  readonly id: string;
  readonly clientId: string;
  readonly clientSecret: string;
  readonly name: string;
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
  readonly group: string;
}

export interface ListPermissionsResponseDto {
  readonly items: readonly PermissionItemDto[];
}
