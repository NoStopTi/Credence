import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { AuthFacade } from './auth.facade';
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

function buildFakeJwt(payload: Record<string, unknown>): string {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const body = btoa(JSON.stringify(payload));
  return `${header}.${body}.sig`;
}

const ACCESS_TOKEN = buildFakeJwt({
  sub: 'user-1',
  email: 'ana@x.com',
  name: 'Ana',
  exp: Math.floor(Date.now() / 1000) + 3600,
});

describe('AuthFacade', () => {
  let facade: AuthFacade;
  let loginUseCase: { execute: ReturnType<typeof vi.fn> };
  let refreshSessionUseCase: { execute: ReturnType<typeof vi.fn> };
  let verifyTwoFactorUseCase: { execute: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    localStorage.clear();
    loginUseCase = { execute: vi.fn() };
    refreshSessionUseCase = { execute: vi.fn() };
    verifyTwoFactorUseCase = { execute: vi.fn() };

    TestBed.configureTestingModule({
      providers: [
        { provide: RegisterUseCase, useValue: { execute: vi.fn() } },
        { provide: LoginUseCase, useValue: loginUseCase },
        { provide: LogoutUseCase, useValue: { execute: vi.fn().mockResolvedValue(undefined) } },
        { provide: ConfirmEmailUseCase, useValue: { execute: vi.fn() } },
        { provide: RefreshSessionUseCase, useValue: refreshSessionUseCase },
        { provide: RequestPasswordResetUseCase, useValue: { execute: vi.fn() } },
        { provide: ResetPasswordUseCase, useValue: { execute: vi.fn() } },
        { provide: SetupTwoFactorUseCase, useValue: { execute: vi.fn() } },
        { provide: ConfirmTwoFactorUseCase, useValue: { execute: vi.fn() } },
        { provide: VerifyTwoFactorUseCase, useValue: verifyTwoFactorUseCase },
        { provide: DisableTwoFactorUseCase, useValue: { execute: vi.fn() } },
      ],
    });
    facade = TestBed.inject(AuthFacade);
  });

  afterEach(() => localStorage.clear());

  it('começa sem sessão', () => {
    expect(facade.isAuthenticated()).toBe(false);
    expect(facade.session()).toBeNull();
  });

  it('bootstrap não faz nada quando não há refresh token salvo', async () => {
    await facade.bootstrap();
    expect(refreshSessionUseCase.execute).not.toHaveBeenCalled();
    expect(facade.isAuthenticated()).toBe(false);
  });

  it('bootstrap restaura a sessão via refresh quando há token salvo', async () => {
    localStorage.setItem('skeleton-app.refreshToken', 'old-refresh');
    refreshSessionUseCase.execute.mockResolvedValue({
      accessToken: ACCESS_TOKEN,
      refreshToken: 'new-refresh',
      expiresAt: '2030-01-01',
    });

    await facade.bootstrap();

    expect(refreshSessionUseCase.execute).toHaveBeenCalledWith('old-refresh');
    expect(facade.isAuthenticated()).toBe(true);
    expect(facade.session()).toEqual({
      userId: 'user-1',
      email: 'ana@x.com',
      name: 'Ana',
      permissions: [],
    });
    expect(localStorage.getItem('skeleton-app.refreshToken')).toBe('new-refresh');
  });

  it('login aplica a sessão quando não há 2FA', async () => {
    loginUseCase.execute.mockResolvedValue({
      userId: 'user-1',
      email: 'ana@x.com',
      name: 'Ana',
      tokens: { accessToken: ACCESS_TOKEN, refreshToken: 'r', expiresAt: '2030-01-01' },
      requiresTwoFactor: false,
      twoFactorTemporaryToken: null,
    });

    await facade.login({ email: 'ana@x.com', password: 'x' });

    expect(facade.isAuthenticated()).toBe(true);
    expect(facade.getAccessToken()).toBe(ACCESS_TOKEN);
  });

  it('login não autentica quando 2FA é exigido', async () => {
    loginUseCase.execute.mockResolvedValue({
      userId: 'user-1',
      email: 'ana@x.com',
      name: 'Ana',
      tokens: null,
      requiresTwoFactor: true,
      twoFactorTemporaryToken: 'temp',
    });

    const result = await facade.login({ email: 'ana@x.com', password: 'x' });

    expect(facade.isAuthenticated()).toBe(false);
    expect(result.twoFactorTemporaryToken).toBe('temp');
  });

  it('verifyTwoFactor aplica a sessão retornada', async () => {
    verifyTwoFactorUseCase.execute.mockResolvedValue({
      userId: 'user-1',
      email: 'ana@x.com',
      name: 'Ana',
      tokens: { accessToken: ACCESS_TOKEN, refreshToken: 'r', expiresAt: '2030-01-01' },
      requiresTwoFactor: false,
      twoFactorTemporaryToken: null,
    });

    await facade.verifyTwoFactor({ userId: 'user-1', temporaryToken: 'temp', code: '123456' });

    expect(facade.isAuthenticated()).toBe(true);
  });

  it('logout limpa sessão, access token e refresh token salvo', async () => {
    loginUseCase.execute.mockResolvedValue({
      userId: 'user-1',
      email: 'ana@x.com',
      name: 'Ana',
      tokens: { accessToken: ACCESS_TOKEN, refreshToken: 'r', expiresAt: '2030-01-01' },
      requiresTwoFactor: false,
      twoFactorTemporaryToken: null,
    });
    await facade.login({ email: 'ana@x.com', password: 'x' });

    await facade.logout();

    expect(facade.isAuthenticated()).toBe(false);
    expect(facade.getAccessToken()).toBeNull();
    expect(localStorage.getItem('skeleton-app.refreshToken')).toBeNull();
  });

  it('refreshAccessToken faz logout e retorna null quando o refresh falha', async () => {
    localStorage.setItem('skeleton-app.refreshToken', 'bad-refresh');
    refreshSessionUseCase.execute.mockRejectedValue(new Error('401'));

    const result = await facade.refreshAccessToken();

    expect(result).toBeNull();
    expect(facade.isAuthenticated()).toBe(false);
    expect(localStorage.getItem('skeleton-app.refreshToken')).toBeNull();
  });

  it('refreshAccessToken retorna null sem tentar chamar a API quando não há refresh token', async () => {
    const result = await facade.refreshAccessToken();
    expect(result).toBeNull();
    expect(refreshSessionUseCase.execute).not.toHaveBeenCalled();
  });
});
