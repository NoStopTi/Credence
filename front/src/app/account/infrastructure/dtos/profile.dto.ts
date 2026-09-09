export interface ProfileResponseDto {
  readonly id: string;
  readonly name: string;
  readonly email: string;
  readonly isEmailConfirmed: boolean;
  readonly twoFactorEnabled: boolean;
  readonly passwordExpiresAt: string;
  readonly isPasswordExpired: boolean;
  readonly createdAt: string;
  readonly lastLoginAt: string | null;
  readonly roleNames: readonly string[];
  readonly permissionCodes: readonly string[];
}

export interface UpdateProfileRequestDto {
  readonly name: string;
}

export interface UpdateProfileResponseDto {
  readonly userId: string;
  readonly name: string;
}

export interface ChangePasswordRequestDto {
  readonly currentPassword: string;
  readonly newPassword: string;
}
