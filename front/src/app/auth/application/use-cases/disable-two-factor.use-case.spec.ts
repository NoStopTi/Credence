import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { DisableTwoFactorUseCase } from './disable-two-factor.use-case';
import { AUTH_REPOSITORY, type AuthRepository } from '../../domain/repositories/auth.repository';

describe('DisableTwoFactorUseCase', () => {
  it('delega o code para o repositório', async () => {
    const repository: Partial<AuthRepository> = {
      disableTwoFactor: vi.fn().mockResolvedValue(undefined),
    };
    TestBed.configureTestingModule({
      providers: [{ provide: AUTH_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(DisableTwoFactorUseCase).execute('123456');

    expect(repository.disableTwoFactor).toHaveBeenCalledWith('123456');
  });
});
