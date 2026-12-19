import { computed, inject, Injectable, signal } from '@angular/core';
import { sessionFromAccessToken } from '../../domain/jwt-decode';
import type { Session, LoginResult, TwoFactorSetup } from '../../domain/models/session.model';
import type { AuthTokens } from '../../domain/models/tokens.model';
import { IDENTITY_ADMIN_PERMISSION } from '../../domain/permissions.const';
import type {
  LoginInput,
  RegisterInput,
  RegisterResult,
  VerifyTwoFactorInput,
} from '../../domain/repositories/auth.repository';
import { ConfirmEmailUseCase } from '../use-cases/confirm-email.use-case';
import { ConfirmTwoFactorUseCase } from '../use-cases/confirm-two-factor.use-case';
import { DisableTwoFactorUseCase } from '../use-cases/disable-two-factor.use-case';
import { LoginUseCase } from '../use-cases/login.use-case';
import { LogoutUseCase } from '../use-cases/logout.use-case';
import { RefreshSessionUseCase } from '../use-cases/refresh-session.use-case';
import { RegisterUseCase } from '../use-cases/register.use-case';
import { RequestPasswordResetUseCase } from '../use-cases/request-password-reset.use-case';
import { ResetPasswordUseCase } from '../use-cases/reset-password.use-case';
import { SetupTwoFactorUseCase } from '../use-cases/setup-two-factor.use-case';
import { VerifyTwoFactorUseCase } from '../use-cases/verify-two-factor.use-case';
import { STORAGE_PREFIX } from '../../../core/config/app-identity.constants';

const REFRESH_TOKEN_STORAGE_KEY = `${STORAGE_PREFIX}.refreshToken`;

/**
 * Fonte única de verdade da sessão no cliente. O access token vive só em
 * memória (signal); o refresh token persiste em localStorage — única opção
 * viável, já que a API não oferece cookie HttpOnly (ver .ai/rules/security.rules.md
 * e a pendência de backend registrada no plano). Ao recarregar a página,
 * `bootstrap()` tenta um refresh silencioso para restaurar a sessão.
 */
@Injectable({ providedIn: 'root' })
export class AuthFacade {
  private readonly registerUseCase = inject(RegisterUseCase);
  private readonly loginUseCase = inject(LoginUseCase);
  private readonly logoutUseCase = inject(LogoutUseCase);
  private readonly confirmEmailUseCase = inject(ConfirmEmailUseCase);
  private readonly refreshSessionUseCase = inject(RefreshSessionUseCase);
  private readonly requestPasswordResetUseCase = inject(RequestPasswordResetUseCase);
  private readonly resetPasswordUseCase = inject(ResetPasswordUseCase);
  private readonly setupTwoFactorUseCase = inject(SetupTwoFactorUseCase);
  private readonly confirmTwoFactorUseCase = inject(ConfirmTwoFactorUseCase);
  private readonly verifyTwoFactorUseCase = inject(VerifyTwoFactorUseCase);
  private readonly disableTwoFactorUseCase = inject(DisableTwoFactorUseCase);

  private readonly _session = signal<Session | null>(null);
  private readonly _accessToken = signal<string | null>(null);
  private readonly _isLoading = signal(false);

  readonly session = this._session.asReadonly();
  readonly isAuthenticated = computed(() => this._session() !== null);
  readonly isAdmin = computed(() => this.hasPermission(IDENTITY_ADMIN_PERMISSION));
  readonly isLoading = this._isLoading.asReadonly();

  /** Lê a sessão atual: dentro de um `computed`, reage à troca de usuário. */
  hasPermission(code: string): boolean {
    return this._session()?.permissions.includes(code) ?? false;
  }

  getAccessToken(): string | null {
    return this._accessToken();
  }

  /** Chamado uma vez na inicialização do app (ver app.config.ts). */
  async bootstrap(): Promise<void> {
    const refreshToken = localStorage.getItem(REFRESH_TOKEN_STORAGE_KEY);
    if (!refreshToken) {
      return;
    }
    await this.refreshAccessToken(refreshToken);
  }

  async register(input: RegisterInput): Promise<RegisterResult> {
    this._isLoading.set(true);
    try {
      return await this.registerUseCase.execute(input);
    } finally {
      this._isLoading.set(false);
    }
  }

  async login(input: LoginInput): Promise<LoginResult> {
    this._isLoading.set(true);
    try {
      const result = await this.loginUseCase.execute(input);
      if (result.tokens) {
        this.applyTokens(result.tokens);
      }
      return result;
    } finally {
      this._isLoading.set(false);
    }
  }

  async verifyTwoFactor(input: VerifyTwoFactorInput): Promise<void> {
    this._isLoading.set(true);
    try {
      const result = await this.verifyTwoFactorUseCase.execute(input);
      if (result.tokens) {
        this.applyTokens(result.tokens);
      }
    } finally {
      this._isLoading.set(false);
    }
  }

  confirmEmail(token: string): Promise<void> {
    return this.confirmEmailUseCase.execute(token);
  }

  requestPasswordReset(email: string): Promise<void> {
    return this.requestPasswordResetUseCase.execute(email);
  }

  resetPassword(token: string, newPassword: string): Promise<void> {
    return this.resetPasswordUseCase.execute(token, newPassword);
  }

  setupTwoFactor(): Promise<TwoFactorSetup> {
    return this.setupTwoFactorUseCase.execute();
  }

  confirmTwoFactor(secret: string, code: string): Promise<void> {
    return this.confirmTwoFactorUseCase.execute(secret, code);
  }

  disableTwoFactor(code: string): Promise<void> {
    return this.disableTwoFactorUseCase.execute(code);
  }

  /**
   * Encerra a sessão nos dois lados. A chamada ao servidor é best-effort: se ela falhar (rede
   * caída, token já expirado), o estado local ainda precisa ser limpo — do contrário o usuário
   * continuaria "logado" numa sessão que não existe mais.
   */
  async logout(): Promise<void> {
    try {
      await this.logoutUseCase.execute();
    } catch {
      // Ignorado de propósito: ver o comentário acima.
    } finally {
      this.clearSession();
    }
  }

  /** Descarta apenas o estado local da sessão, sem chamar o servidor. */
  clearSession(): void {
    this._session.set(null);
    this._accessToken.set(null);
    localStorage.removeItem(REFRESH_TOKEN_STORAGE_KEY);
  }

  /** Usado pelo interceptor HTTP quando uma requisição falha com 401. */
  async refreshAccessToken(refreshTokenOverride?: string): Promise<string | null> {
    const refreshToken = refreshTokenOverride ?? localStorage.getItem(REFRESH_TOKEN_STORAGE_KEY);
    if (!refreshToken) {
      return null;
    }
    try {
      const tokens = await this.refreshSessionUseCase.execute(refreshToken);
      this.applyTokens(tokens);
      return tokens.accessToken;
    } catch {
      this.clearSession();
      return null;
    }
  }

  private applyTokens(tokens: AuthTokens): void {
    this._accessToken.set(tokens.accessToken);
    this._session.set(sessionFromAccessToken(tokens.accessToken));
    localStorage.setItem(REFRESH_TOKEN_STORAGE_KEY, tokens.refreshToken);
  }
}
