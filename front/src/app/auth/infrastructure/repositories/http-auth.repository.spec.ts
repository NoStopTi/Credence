import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { HttpAuthRepository } from './http-auth.repository';

describe('HttpAuthRepository', () => {
  let repository: HttpAuthRepository;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(HttpAuthRepository);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('register envia name/email/password e mapeia a resposta', async () => {
    const promise = repository.register({ name: 'Ana', email: 'ana@x.com', password: 'Abc123!@' });
    const req = httpMock.expectOne('/v1/auth/register');
    expect(req.request.method).toBe('POST');
    req.flush({ userId: '1', email: 'ana@x.com', name: 'Ana' });
    expect(await promise).toEqual({ userId: '1', email: 'ana@x.com', name: 'Ana' });
  });

  it('login mapeia tokens quando presentes', async () => {
    const promise = repository.login({ email: 'ana@x.com', password: 'Abc123!@' });
    const req = httpMock.expectOne('/v1/auth/login');
    req.flush({
      userId: '1',
      email: 'ana@x.com',
      name: 'Ana',
      token: { accessToken: 'a', refreshToken: 'r', expiresAt: '2030-01-01' },
      requiresTwoFactor: false,
      twoFactorTemporaryToken: null,
    });
    const result = await promise;
    expect(result.tokens).toEqual({ accessToken: 'a', refreshToken: 'r', expiresAt: '2030-01-01' });
    expect(result.requiresTwoFactor).toBe(false);
  });

  it('login mapeia tokens nulos quando 2FA é exigido', async () => {
    const promise = repository.login({ email: 'ana@x.com', password: 'Abc123!@' });
    const req = httpMock.expectOne('/v1/auth/login');
    req.flush({
      userId: '1',
      email: 'ana@x.com',
      name: 'Ana',
      token: null,
      requiresTwoFactor: true,
      twoFactorTemporaryToken: 'temp-token',
    });
    const result = await promise;
    expect(result.tokens).toBeNull();
    expect(result.requiresTwoFactor).toBe(true);
    expect(result.twoFactorTemporaryToken).toBe('temp-token');
  });

  it('confirmEmail envia o token no corpo', async () => {
    const promise = repository.confirmEmail('tok-123');
    const req = httpMock.expectOne('/v1/auth/confirm-email');
    expect(req.request.body).toEqual({ token: 'tok-123' });
    req.flush({ message: 'ok' });
    await promise;
  });

  it('refresh envia { token } e mapeia o novo par de tokens', async () => {
    const promise = repository.refresh('refresh-abc');
    const req = httpMock.expectOne('/v1/auth/refresh');
    expect(req.request.body).toEqual({ token: 'refresh-abc' });
    req.flush({ token: { accessToken: 'new-a', refreshToken: 'new-r', expiresAt: '2030-01-01' } });
    expect(await promise).toEqual({
      accessToken: 'new-a',
      refreshToken: 'new-r',
      expiresAt: '2030-01-01',
    });
  });

  it('requestPasswordReset envia o e-mail', async () => {
    const promise = repository.requestPasswordReset('ana@x.com');
    const req = httpMock.expectOne('/v1/auth/password/reset-request');
    expect(req.request.body).toEqual({ email: 'ana@x.com' });
    req.flush({ message: 'ok' });
    await promise;
  });

  it('resetPassword envia token e nova senha', async () => {
    const promise = repository.resetPassword('tok', 'NovaSenha123!');
    const req = httpMock.expectOne('/v1/auth/password/reset');
    expect(req.request.body).toEqual({ token: 'tok', newPassword: 'NovaSenha123!' });
    req.flush({ message: 'ok' });
    await promise;
  });

  it('setupTwoFactor faz GET e mapeia secret/qrCodeUri', async () => {
    const promise = repository.setupTwoFactor();
    const req = httpMock.expectOne('/v1/auth/two-factor/setup');
    expect(req.request.method).toBe('GET');
    req.flush({ secret: 'SECRET', qrCodeUri: 'otpauth://totp/x' });
    expect(await promise).toEqual({ secret: 'SECRET', qrCodeUri: 'otpauth://totp/x' });
  });

  it('confirmTwoFactor envia secret e code', async () => {
    const promise = repository.confirmTwoFactor('SECRET', '123456');
    const req = httpMock.expectOne('/v1/auth/two-factor/confirm');
    expect(req.request.body).toEqual({ secret: 'SECRET', code: '123456' });
    req.flush({ message: 'ok' });
    await promise;
  });

  it('verifyTwoFactor envia userId/temporaryToken/code e mapeia a resposta', async () => {
    const promise = repository.verifyTwoFactor({
      userId: '1',
      temporaryToken: 'temp',
      code: '123456',
    });
    const req = httpMock.expectOne('/v1/auth/two-factor/verify');
    expect(req.request.body).toEqual({ userId: '1', temporaryToken: 'temp', code: '123456' });
    req.flush({
      userId: '1',
      email: 'ana@x.com',
      name: 'Ana',
      token: { accessToken: 'a', refreshToken: 'r', expiresAt: '2030-01-01' },
      requiresTwoFactor: false,
      twoFactorTemporaryToken: null,
    });
    const result = await promise;
    expect(result.tokens?.accessToken).toBe('a');
  });

  it('disableTwoFactor faz DELETE com o code no corpo', async () => {
    const promise = repository.disableTwoFactor('123456');
    const req = httpMock.expectOne('/v1/auth/two-factor/disable');
    expect(req.request.method).toBe('DELETE');
    expect(req.request.body).toEqual({ code: '123456' });
    req.flush({ message: 'ok' });
    await promise;
  });
});
