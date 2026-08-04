import type { AuthTokens } from './tokens.model';

export interface Session {
  readonly userId: string;
  readonly email: string;
  readonly name: string;
  readonly permissions: readonly string[];
}

export interface LoginResult {
  readonly userId: string;
  readonly email: string;
  readonly name: string;
  readonly tokens: AuthTokens | null;
  readonly requiresTwoFactor: boolean;
  readonly twoFactorTemporaryToken: string | null;
}

export interface TwoFactorSetup {
  readonly secret: string;
  readonly qrCodeUri: string;
}
