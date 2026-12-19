import { vi } from 'vitest';
import type { AdminRepository } from '../../../domain/repositories/admin.repository';

/**
 * Stub completo do AdminRepository, com todos os métodos mockados.
 *
 * Existe para que cada spec sobrescreva apenas o método que está exercitando: montar o objeto
 * inteiro em cada arquivo fazia com que qualquer método novo na porta quebrasse a compilação de
 * todos os specs de uma vez, sem que nenhum deles tivesse mudado de comportamento.
 */
export function createAdminRepositoryStub(
  overrides: Partial<AdminRepository> = {},
): AdminRepository {
  return {
    listUsers: vi.fn(),
    getUser: vi.fn(),
    createUser: vi.fn(),
    updateUser: vi.fn(),
    deleteUser: vi.fn(),
    setUserRoles: vi.fn(),
    lockUser: vi.fn(),
    unlockUser: vi.fn(),
    resetUserPassword: vi.fn(),
    resendEmailConfirmation: vi.fn(),
    confirmUserEmail: vi.fn(),
    revokeUserSessions: vi.fn(),
    disableUserTwoFactor: vi.fn(),
    listRoles: vi.fn(),
    getRole: vi.fn(),
    createRole: vi.fn(),
    updateRole: vi.fn(),
    deleteRole: vi.fn(),
    assignRole: vi.fn(),
    removeRole: vi.fn(),
    listClients: vi.fn(),
    createClient: vi.fn(),
    updateClient: vi.fn(),
    deleteClient: vi.fn(),
    revokeClient: vi.fn(),
    reactivateClient: vi.fn(),
    rotateClientSecret: vi.fn(),
    listPermissions: vi.fn(),
    ...overrides,
  };
}
