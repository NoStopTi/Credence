import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { ConfirmTwoFactorUseCase } from './confirm-two-factor.use-case';
import { AUTH_REPOSITORY, type AuthRepository } from '../../domain/repositories/auth.repository';

describe('ConfirmTwoFactorUseCase', () => {
  it('delega secret e code para o repositório', async () => {
    const repository: Partial<AuthRepository> = {
      confirmTwoFactor: vi.fn().mockResolvedValue(undefined),
    };
    TestBed.configureTestingModule({
      providers: [{ provide: AUTH_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(ConfirmTwoFactorUseCase).execute('SECRET', '123456');

    expect(repository.confirmTwoFactor).toHaveBeenCalledWith('SECRET', '123456');
  });
});
