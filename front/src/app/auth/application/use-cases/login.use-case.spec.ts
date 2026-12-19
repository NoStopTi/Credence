import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { LoginUseCase } from './login.use-case';
import { AUTH_REPOSITORY, type AuthRepository } from '../../domain/repositories/auth.repository';

describe('LoginUseCase', () => {
  it('delega para o repositório e retorna o resultado', async () => {
    const loginResult = {
      userId: '1',
      email: 'a@x.com',
      name: 'A',
      tokens: null,
      requiresTwoFactor: false,
      twoFactorTemporaryToken: null,
    };
    const repository: Partial<AuthRepository> = { login: vi.fn().mockResolvedValue(loginResult) };
    TestBed.configureTestingModule({
      providers: [{ provide: AUTH_REPOSITORY, useValue: repository }],
    });

    const useCase = TestBed.inject(LoginUseCase);
    const result = await useCase.execute({ email: 'a@x.com', password: 'x' });

    expect(repository.login).toHaveBeenCalledWith({ email: 'a@x.com', password: 'x' });
    expect(result).toEqual(loginResult);
  });
});
