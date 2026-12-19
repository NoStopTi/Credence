import type { Profile, UpdateProfileResult } from '../../domain/repositories/profile.repository';
import type { ProfileResponseDto, UpdateProfileResponseDto } from '../dtos/profile.dto';

export function toProfile(dto: ProfileResponseDto): Profile {
  return {
    id: dto.id,
    name: dto.name,
    email: dto.email,
    isEmailConfirmed: dto.isEmailConfirmed,
    twoFactorEnabled: dto.twoFactorEnabled,
    passwordExpiresAt: dto.passwordExpiresAt,
    isPasswordExpired: dto.isPasswordExpired,
    createdAt: dto.createdAt,
    lastLoginAt: dto.lastLoginAt,
    roleNames: dto.roleNames,
    permissionCodes: dto.permissionCodes,
  };
}

export function toUpdateProfileResult(dto: UpdateProfileResponseDto): UpdateProfileResult {
  return { userId: dto.userId, name: dto.name };
}
