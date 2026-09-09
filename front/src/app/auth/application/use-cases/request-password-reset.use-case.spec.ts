import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { RequestPasswordResetUseCase } from './request-password-reset.use-case';
import { AUTH_REPOSITORY, type AuthRepository } from '../../domain/repositories/auth.repository';

describe('RequestPasswordResetUseCase', () => {
  it('delega o e-mail para o repositório', async () => {
    const repository: Partial<AuthRepository> = {
      requestPasswordReset: vi.fn().mockResolvedValue(undefined),
    };
    TestBed.configureTestingModule({
      providers: [{ provide: AUTH_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(RequestPasswordResetUseCase).execute('a@x.com');

    expect(repository.requestPasswordReset).toHaveBeenCalledWith('a@x.com');
  });
});
