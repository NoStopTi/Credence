import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';
import { DeleteClientUseCase } from './delete-client.use-case';
import { DeleteRoleUseCase } from './delete-role.use-case';
import { GetRoleUseCase } from './get-role.use-case';
import { RotateClientSecretUseCase } from './rotate-client-secret.use-case';
import { UpdateClientUseCase } from './update-client.use-case';
import { UpdateRoleUseCase } from './update-role.use-case';
import { createAdminRepositoryStub } from './testing/admin-repository.stub';

const SAMPLE_VIEW = 'sample.view';

describe('Use cases de papéis e clients', () => {
  it('GetRoleUseCase repassa o id', async () => {
    const repository = createAdminRepositoryStub({ getRole: vi.fn().mockResolvedValue(null) });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(GetRoleUseCase).execute('role-1');

    expect(repository.getRole).toHaveBeenCalledWith('role-1');
  });

  it('UpdateRoleUseCase repassa id, nome e permissões', async () => {
    const repository = createAdminRepositoryStub({ updateRole: vi.fn().mockResolvedValue(null) });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    const input = { name: 'Suporte', permissionCodes: [SAMPLE_VIEW] };
    await TestBed.inject(UpdateRoleUseCase).execute('role-1', input);

    expect(repository.updateRole).toHaveBeenCalledWith('role-1', input);
  });

  it('DeleteRoleUseCase repassa o id', async () => {
    const repository = createAdminRepositoryStub({
      deleteRole: vi.fn().mockResolvedValue(undefined),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(DeleteRoleUseCase).execute('role-1');

    expect(repository.deleteRole).toHaveBeenCalledWith('role-1');
  });

  it('UpdateClientUseCase repassa id, nome e permissões', async () => {
    const repository = createAdminRepositoryStub({ updateClient: vi.fn().mockResolvedValue(null) });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    const input = { name: 'Agente', permissionCodes: ['machines.heartbeat'] };
    await TestBed.inject(UpdateClientUseCase).execute('client-1', input);

    expect(repository.updateClient).toHaveBeenCalledWith('client-1', input);
  });

  it('RotateClientSecretUseCase devolve o novo secret', async () => {
    const result = {
      id: 'client-1',
      clientId: 'cid-1',
      clientSecret: 'novo-segredo',
      name: 'Agente',
    };
    const repository = createAdminRepositoryStub({
      rotateClientSecret: vi.fn().mockResolvedValue(result),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    const response = await TestBed.inject(RotateClientSecretUseCase).execute('client-1');

    expect(repository.rotateClientSecret).toHaveBeenCalledWith('client-1');
    expect(response.clientSecret).toBe('novo-segredo');
  });

  it('DeleteClientUseCase repassa o id', async () => {
    const repository = createAdminRepositoryStub({
      deleteClient: vi.fn().mockResolvedValue(undefined),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(DeleteClientUseCase).execute('client-1');

    expect(repository.deleteClient).toHaveBeenCalledWith('client-1');
  });
});
