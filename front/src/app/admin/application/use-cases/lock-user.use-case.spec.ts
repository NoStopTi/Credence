import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { LockUserUseCase } from './lock-user.use-case';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';
import { createAdminRepositoryStub } from './testing/admin-repository.stub';

describe('LockUserUseCase', () => {
  it('delega userId e motivo para o repositório', async () => {
    const repository = createAdminRepositoryStub({
      lockUser: vi.fn().mockResolvedValue(undefined),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(LockUserUseCase).execute('user-1', 'motivo');

    expect(repository.lockUser).toHaveBeenCalledWith('user-1', 'motivo');
  });
});
