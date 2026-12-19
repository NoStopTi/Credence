import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { ConfirmEmailUseCase } from './confirm-email.use-case';
import { AUTH_REPOSITORY, type AuthRepository } from '../../domain/repositories/auth.repository';

describe('ConfirmEmailUseCase', () => {
  it('delega o token para o repositório', async () => {
    const repository: Partial<AuthRepository> = {
      confirmEmail: vi.fn().mockResolvedValue(undefined),
    };
    TestBed.configureTestingModule({
      providers: [{ provide: AUTH_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(ConfirmEmailUseCase).execute('tok-123');

    expect(repository.confirmEmail).toHaveBeenCalledWith('tok-123');
  });
});
