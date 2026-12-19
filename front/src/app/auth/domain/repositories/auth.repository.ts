import { InjectionToken } from '@angular/core';
import type { AuthTokens } from '../models/tokens.model';
import type { LoginResult, TwoFactorSetup } from '../models/session.model';

export interface RegisterInput {
  readonly name: string;
  readonly email: string;
  readonly password: string;
}

export interface RegisterResult {
  readonly userId: string;
  readonly email: string;
  readonly name: string;
}

export interface LoginInput {
  readonly email: string;
  readonly password: string;
}

export interface VerifyTwoFactorInput {
  readonly userId: string;
  readonly temporaryToken: string;
  readonly code: string;
}

/**
 * Porta de saída do bounded context de autenticação (mapeia 1:1 o
 * UserContext do backend). Implementação HTTP concreta em
 * infrastructure/repositories/http-auth.repository.ts.
 */
export interface AuthRepository {
  register(input: RegisterInput): Promise<RegisterResult>;
  login(input: LoginInput): Promise<LoginResult>;
  confirmEmail(token: string): Promise<void>;
  refresh(refreshToken: string): Promise<AuthTokens>;
  requestPasswordReset(email: string): Promise<void>;
  resetPassword(token: string, newPassword: string): Promise<void>;
  setupTwoFactor(): Promise<TwoFactorSetup>;
  confirmTwoFactor(secret: string, code: string): Promise<void>;
  verifyTwoFactor(input: VerifyTwoFactorInput): Promise<LoginResult>;
  disableTwoFactor(code: string): Promise<void>;

  /** Revoga o refresh token no servidor. Sem isso, sair no navegador não encerra a sessão. */
  logout(): Promise<void>;
}

export const AUTH_REPOSITORY = new InjectionToken<AuthRepository>('AuthRepository');
