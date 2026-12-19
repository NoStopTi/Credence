import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { RefreshSessionUseCase } from './refresh-session.use-case';
import { AUTH_REPOSITORY, type AuthRepository } from '../../domain/repositories/auth.repository';

describe('RefreshSessionUseCase', () => {
  it('delega o refresh token e retorna os novos tokens', async () => {
    const tokens = { accessToken: 'a', refreshToken: 'r', expiresAt: '2030-01-01' };
    const repository: Partial<AuthRepository> = { refresh: vi.fn().mockResolvedValue(tokens) };
    TestBed.configureTestingModule({
      providers: [{ provide: AUTH_REPOSITORY, useValue: repository }],
    });

    const result = await TestBed.inject(RefreshSessionUseCase).execute('old-refresh');

    expect(repository.refresh).toHaveBeenCalledWith('old-refresh');
    expect(result).toEqual(tokens);
  });
});
