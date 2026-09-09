import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { ResetPasswordUseCase } from './reset-password.use-case';
import { AUTH_REPOSITORY, type AuthRepository } from '../../domain/repositories/auth.repository';

describe('ResetPasswordUseCase', () => {
  it('delega token e nova senha para o repositório', async () => {
    const repository: Partial<AuthRepository> = {
      resetPassword: vi.fn().mockResolvedValue(undefined),
    };
    TestBed.configureTestingModule({
      providers: [{ provide: AUTH_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(ResetPasswordUseCase).execute('tok', 'NovaSenha123!');

    expect(repository.resetPassword).toHaveBeenCalledWith('tok', 'NovaSenha123!');
  });
});
