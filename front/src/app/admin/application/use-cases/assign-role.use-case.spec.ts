import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { AssignRoleUseCase } from './assign-role.use-case';
import { ADMIN_REPOSITORY, type AdminRepository } from '../../domain/repositories/admin.repository';

describe('AssignRoleUseCase', () => {
  it('delega userId e roleId para o repositório', async () => {
    const repository: AdminRepository = {
      lockUser: vi.fn(),
      unlockUser: vi.fn(),
      createRole: vi.fn(),
      assignRole: vi.fn().mockResolvedValue(undefined),
      removeRole: vi.fn(),
      createClient: vi.fn(),
      listUsers: vi.fn(),
      listRoles: vi.fn(),
      listClients: vi.fn(),
      listPermissions: vi.fn(),
      revokeClient: vi.fn(),
      reactivateClient: vi.fn(),
    };
    TestBed.configureTestingModule({ providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }] });

    await TestBed.inject(AssignRoleUseCase).execute('user-1', 'role-1');

    expect(repository.assignRole).toHaveBeenCalledWith('user-1', 'role-1');
  });
});
