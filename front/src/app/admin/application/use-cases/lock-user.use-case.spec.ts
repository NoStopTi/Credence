import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { LockUserUseCase } from './lock-user.use-case';
import { ADMIN_REPOSITORY, type AdminRepository } from '../../domain/repositories/admin.repository';

describe('LockUserUseCase', () => {
  it('delega userId e motivo para o repositório', async () => {
    const repository: AdminRepository = {
      lockUser: vi.fn().mockResolvedValue(undefined),
      unlockUser: vi.fn(),
      createRole: vi.fn(),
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

    await TestBed.inject(LockUserUseCase).execute('user-1', 'motivo');

    expect(repository.lockUser).toHaveBeenCalledWith('user-1', 'motivo');
  });
});
