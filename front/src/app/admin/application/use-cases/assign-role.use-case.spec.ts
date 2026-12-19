import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { AssignRoleUseCase } from './assign-role.use-case';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';
import { createAdminRepositoryStub } from './testing/admin-repository.stub';

describe('AssignRoleUseCase', () => {
  it('delega userId e roleId para o repositório', async () => {
    const repository = createAdminRepositoryStub({
      assignRole: vi.fn().mockResolvedValue(undefined),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(AssignRoleUseCase).execute('user-1', 'role-1');

    expect(repository.assignRole).toHaveBeenCalledWith('user-1', 'role-1');
  });
});
