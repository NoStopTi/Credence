import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { RemoveRoleUseCase } from './remove-role.use-case';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';
import { createAdminRepositoryStub } from './testing/admin-repository.stub';

describe('RemoveRoleUseCase', () => {
  it('delega userId e roleId para o repositório', async () => {
    const repository = createAdminRepositoryStub({
      removeRole: vi.fn().mockResolvedValue(undefined),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(RemoveRoleUseCase).execute('user-1', 'role-1');

    expect(repository.removeRole).toHaveBeenCalledWith('user-1', 'role-1');
  });
});
