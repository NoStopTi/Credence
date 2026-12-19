import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { VerifyTwoFactorUseCase } from './verify-two-factor.use-case';
import { AUTH_REPOSITORY, type AuthRepository } from '../../domain/repositories/auth.repository';

describe('VerifyTwoFactorUseCase', () => {
  it('delega userId/temporaryToken/code e retorna o resultado', async () => {
    const loginResult = {
      userId: '1',
      email: 'a@x.com',
      name: 'A',
      tokens: { accessToken: 'a', refreshToken: 'r', expiresAt: '2030-01-01' },
      requiresTwoFactor: false,
      twoFactorTemporaryToken: null,
    };
    const repository: Partial<AuthRepository> = {
      verifyTwoFactor: vi.fn().mockResolvedValue(loginResult),
    };
    TestBed.configureTestingModule({
      providers: [{ provide: AUTH_REPOSITORY, useValue: repository }],
    });

    const input = { userId: '1', temporaryToken: 'temp', code: '123456' };
    const result = await TestBed.inject(VerifyTwoFactorUseCase).execute(input);

    expect(repository.verifyTwoFactor).toHaveBeenCalledWith(input);
    expect(result).toEqual(loginResult);
  });
});
