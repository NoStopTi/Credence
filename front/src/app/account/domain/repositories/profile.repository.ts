import { InjectionToken } from '@angular/core';

/** Perfil do próprio usuário autenticado, vindo de GET /v1/me. */
export interface Profile {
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

export interface UpdateProfileResult {
  readonly userId: string;
  readonly name: string;
}

export interface ProfileRepository {
  getProfile(): Promise<Profile>;
  updateProfile(name: string): Promise<UpdateProfileResult>;
  changePassword(currentPassword: string, newPassword: string): Promise<void>;
}

export const PROFILE_REPOSITORY = new InjectionToken<ProfileRepository>('ProfileRepository');
