import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { UnlockUserUseCase } from './unlock-user.use-case';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';
import { createAdminRepositoryStub } from './testing/admin-repository.stub';

describe('UnlockUserUseCase', () => {
  it('delega userId para o repositório', async () => {
    const repository = createAdminRepositoryStub({
      unlockUser: vi.fn().mockResolvedValue(undefined),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(UnlockUserUseCase).execute('user-1');

    expect(repository.unlockUser).toHaveBeenCalledWith('user-1');
  });
});
