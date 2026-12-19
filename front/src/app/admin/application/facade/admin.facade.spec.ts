import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { AdminFacade } from './admin.facade';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';
import { createAdminRepositoryStub } from '../use-cases/testing/admin-repository.stub';
import { AssignRoleUseCase } from '../use-cases/assign-role.use-case';
import { CreateClientUseCase } from '../use-cases/create-client.use-case';
import { CreateRoleUseCase } from '../use-cases/create-role.use-case';
import { ListClientsUseCase } from '../use-cases/list-clients.use-case';
import { ListPermissionsUseCase } from '../use-cases/list-permissions.use-case';
import { ListRolesUseCase } from '../use-cases/list-roles.use-case';
import { ListUsersUseCase } from '../use-cases/list-users.use-case';
import { LockUserUseCase } from '../use-cases/lock-user.use-case';
import { ReactivateClientUseCase } from '../use-cases/reactivate-client.use-case';
import { RemoveRoleUseCase } from '../use-cases/remove-role.use-case';
import { RevokeClientUseCase } from '../use-cases/revoke-client.use-case';
import { UnlockUserUseCase } from '../use-cases/unlock-user.use-case';

describe('AdminFacade', () => {
  let lockUserUseCase: { execute: ReturnType<typeof vi.fn> };
  let unlockUserUseCase: { execute: ReturnType<typeof vi.fn> };
  let createRoleUseCase: { execute: ReturnType<typeof vi.fn> };
  let assignRoleUseCase: { execute: ReturnType<typeof vi.fn> };
  let removeRoleUseCase: { execute: ReturnType<typeof vi.fn> };
  let createClientUseCase: { execute: ReturnType<typeof vi.fn> };
  let listUsersUseCase: { execute: ReturnType<typeof vi.fn> };
  let listRolesUseCase: { execute: ReturnType<typeof vi.fn> };
  let listClientsUseCase: { execute: ReturnType<typeof vi.fn> };
  let listPermissionsUseCase: { execute: ReturnType<typeof vi.fn> };
  let revokeClientUseCase: { execute: ReturnType<typeof vi.fn> };
  let reactivateClientUseCase: { execute: ReturnType<typeof vi.fn> };
  let facade: AdminFacade;

  beforeEach(() => {
    lockUserUseCase = { execute: vi.fn().mockResolvedValue(undefined) };
    unlockUserUseCase = { execute: vi.fn().mockResolvedValue(undefined) };
    createRoleUseCase = { execute: vi.fn().mockResolvedValue({ roleId: 'role-1' }) };
    assignRoleUseCase = { execute: vi.fn().mockResolvedValue(undefined) };
    removeRoleUseCase = { execute: vi.fn().mockResolvedValue(undefined) };
    createClientUseCase = { execute: vi.fn().mockResolvedValue({ clientId: 'cid-1' }) };
    listUsersUseCase = {
      execute: vi.fn().mockResolvedValue({ items: [], totalCount: 0, page: 1, pageSize: 20 }),
    };
    listRolesUseCase = { execute: vi.fn().mockResolvedValue([]) };
    listClientsUseCase = { execute: vi.fn().mockResolvedValue([]) };
    listPermissionsUseCase = { execute: vi.fn().mockResolvedValue([]) };
    revokeClientUseCase = { execute: vi.fn().mockResolvedValue(undefined) };
    reactivateClientUseCase = { execute: vi.fn().mockResolvedValue(undefined) };
    TestBed.configureTestingModule({
      providers: [
        // Os use cases que este spec não substitui resolvem a porta real; o stub evita que
        // cada método novo da AdminFacade quebre o teste por falta de provider.
        { provide: ADMIN_REPOSITORY, useValue: createAdminRepositoryStub() },
        { provide: LockUserUseCase, useValue: lockUserUseCase },
        { provide: UnlockUserUseCase, useValue: unlockUserUseCase },
        { provide: CreateRoleUseCase, useValue: createRoleUseCase },
        { provide: AssignRoleUseCase, useValue: assignRoleUseCase },
        { provide: RemoveRoleUseCase, useValue: removeRoleUseCase },
        { provide: CreateClientUseCase, useValue: createClientUseCase },
        { provide: ListUsersUseCase, useValue: listUsersUseCase },
        { provide: ListRolesUseCase, useValue: listRolesUseCase },
        { provide: ListClientsUseCase, useValue: listClientsUseCase },
        { provide: ListPermissionsUseCase, useValue: listPermissionsUseCase },
        { provide: RevokeClientUseCase, useValue: revokeClientUseCase },
        { provide: ReactivateClientUseCase, useValue: reactivateClientUseCase },
      ],
    });
    facade = TestBed.inject(AdminFacade);
  });

  it('lockUser delega para o use case e controla isLoading', async () => {
    const promise = facade.lockUser('user-1', 'motivo');
    expect(facade.isLoading()).toBe(true);
    await promise;
    expect(lockUserUseCase.execute).toHaveBeenCalledWith('user-1', 'motivo');
    expect(facade.isLoading()).toBe(false);
  });

  it('unlockUser delega para o use case e controla isLoading', async () => {
    const promise = facade.unlockUser('user-1');
    expect(facade.isLoading()).toBe(true);
    await promise;
    expect(unlockUserUseCase.execute).toHaveBeenCalledWith('user-1');
    expect(facade.isLoading()).toBe(false);
  });

  it('createRole delega para o use case e controla isLoading', async () => {
    const input = { name: 'suporte', permissionCodes: ['identity.admin'] };
    const promise = facade.createRole(input);
    expect(facade.isLoading()).toBe(true);
    const result = await promise;
    expect(createRoleUseCase.execute).toHaveBeenCalledWith(input);
    expect(result).toEqual({ roleId: 'role-1' });
    expect(facade.isLoading()).toBe(false);
  });

  it('assignRole delega para o use case e controla isLoading', async () => {
    const promise = facade.assignRole('user-1', 'role-1');
    expect(facade.isLoading()).toBe(true);
    await promise;
    expect(assignRoleUseCase.execute).toHaveBeenCalledWith('user-1', 'role-1');
    expect(facade.isLoading()).toBe(false);
  });

  it('removeRole delega para o use case e controla isLoading', async () => {
    const promise = facade.removeRole('user-1', 'role-1');
    expect(facade.isLoading()).toBe(true);
    await promise;
    expect(removeRoleUseCase.execute).toHaveBeenCalledWith('user-1', 'role-1');
    expect(facade.isLoading()).toBe(false);
  });

  it('createClient delega para o use case e controla isLoading', async () => {
    const input = { name: 'integracao-erp', permissionCodes: ['identity.admin'] };
    const promise = facade.createClient(input);
    expect(facade.isLoading()).toBe(true);
    const result = await promise;
    expect(createClientUseCase.execute).toHaveBeenCalledWith(input);
    expect(result).toEqual({ clientId: 'cid-1' });
    expect(facade.isLoading()).toBe(false);
  });
});
