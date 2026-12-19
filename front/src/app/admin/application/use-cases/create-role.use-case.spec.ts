import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { CreateRoleUseCase } from './create-role.use-case';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';
import { createAdminRepositoryStub } from './testing/admin-repository.stub';

describe('CreateRoleUseCase', () => {
  it('delega o input para o repositório e retorna o resultado', async () => {
    const result = { roleId: 'role-1', name: 'suporte', permissionCodes: ['identity.admin'] };
    const repository = createAdminRepositoryStub({
      createRole: vi.fn().mockResolvedValue(result),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    const input = { name: 'suporte', permissionCodes: ['identity.admin'] };
    const actual = await TestBed.inject(CreateRoleUseCase).execute(input);

    expect(repository.createRole).toHaveBeenCalledWith(input);
    expect(actual).toEqual(result);
  });
});
