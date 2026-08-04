import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { CreateRoleUseCase } from './create-role.use-case';
import { ADMIN_REPOSITORY, type AdminRepository } from '../../domain/repositories/admin.repository';

describe('CreateRoleUseCase', () => {
  it('delega o input para o repositório e retorna o resultado', async () => {
    const result = { roleId: 'role-1', name: 'suporte', permissionCodes: ['identity.admin'] };
    const repository: AdminRepository = {
      lockUser: vi.fn(),
      unlockUser: vi.fn(),
      createRole: vi.fn().mockResolvedValue(result),
      assignRole: vi.fn(),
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

    const input = { name: 'suporte', permissionCodes: ['identity.admin'] };
    const actual = await TestBed.inject(CreateRoleUseCase).execute(input);

    expect(repository.createRole).toHaveBeenCalledWith(input);
    expect(actual).toEqual(result);
  });
});
