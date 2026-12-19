import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';
import { ConfirmUserEmailUseCase } from './confirm-user-email.use-case';
import { CreateUserUseCase } from './create-user.use-case';
import { DeleteUserUseCase } from './delete-user.use-case';
import { DisableUserTwoFactorUseCase } from './disable-user-two-factor.use-case';
import { GetUserUseCase } from './get-user.use-case';
import { ListUsersUseCase } from './list-users.use-case';
import { ResendEmailConfirmationUseCase } from './resend-email-confirmation.use-case';
import { ResetUserPasswordUseCase } from './reset-user-password.use-case';
import { RevokeUserSessionsUseCase } from './revoke-user-sessions.use-case';
import { SetUserRolesUseCase } from './set-user-roles.use-case';
import { UpdateUserUseCase } from './update-user.use-case';
import { createAdminRepositoryStub } from './testing/admin-repository.stub';

describe('Use cases de gerenciamento de usuário', () => {
  it('ListUsersUseCase repassa busca, filtro de papel e paginação', async () => {
    const repository = createAdminRepositoryStub({ listUsers: vi.fn().mockResolvedValue(null) });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(ListUsersUseCase).execute('ana', 'role-1', 2, 20);

    expect(repository.listUsers).toHaveBeenCalledWith('ana', 'role-1', 2, 20);
  });

  it('GetUserUseCase repassa o id', async () => {
    const repository = createAdminRepositoryStub({ getUser: vi.fn().mockResolvedValue(null) });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(GetUserUseCase).execute('user-1');

    expect(repository.getUser).toHaveBeenCalledWith('user-1');
  });

  it('CreateUserUseCase repassa o input e devolve a senha gerada', async () => {
    const result = {
      userId: 'user-1',
      name: 'Ana',
      email: 'ana@example.com',
      isEmailConfirmed: true,
      generatedPassword: 'senha-temporaria',
      roleNames: ['Suporte'],
    };
    const repository = createAdminRepositoryStub({
      createUser: vi.fn().mockResolvedValue(result),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    const input = {
      name: 'Ana',
      email: 'ana@example.com',
      password: null,
      confirmEmail: true,
      roleIds: ['role-1'],
    };
    const response = await TestBed.inject(CreateUserUseCase).execute(input);

    expect(repository.createUser).toHaveBeenCalledWith(input);
    expect(response.generatedPassword).toBe('senha-temporaria');
  });

  it('UpdateUserUseCase repassa id e input', async () => {
    const repository = createAdminRepositoryStub({ updateUser: vi.fn().mockResolvedValue(null) });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    const input = { name: 'Ana Maria', email: 'ana@example.com' };
    await TestBed.inject(UpdateUserUseCase).execute('user-1', input);

    expect(repository.updateUser).toHaveBeenCalledWith('user-1', input);
  });

  it('SetUserRolesUseCase repassa a lista completa de papéis', async () => {
    const repository = createAdminRepositoryStub({ setUserRoles: vi.fn().mockResolvedValue(null) });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(SetUserRolesUseCase).execute('user-1', ['role-1', 'role-2']);

    expect(repository.setUserRoles).toHaveBeenCalledWith('user-1', ['role-1', 'role-2']);
  });

  it('ResetUserPasswordUseCase repassa id e opções', async () => {
    const repository = createAdminRepositoryStub({
      resetUserPassword: vi.fn().mockResolvedValue(null),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    const input = { newPassword: null, requireChangeOnNextLogin: true };
    await TestBed.inject(ResetUserPasswordUseCase).execute('user-1', input);

    expect(repository.resetUserPassword).toHaveBeenCalledWith('user-1', input);
  });

  it('DeleteUserUseCase repassa o id', async () => {
    const repository = createAdminRepositoryStub({
      deleteUser: vi.fn().mockResolvedValue(undefined),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(DeleteUserUseCase).execute('user-1');

    expect(repository.deleteUser).toHaveBeenCalledWith('user-1');
  });

  it('as ações de conta repassam o id do usuário', async () => {
    const repository = createAdminRepositoryStub({
      resendEmailConfirmation: vi.fn().mockResolvedValue(undefined),
      confirmUserEmail: vi.fn().mockResolvedValue(undefined),
      revokeUserSessions: vi.fn().mockResolvedValue(undefined),
      disableUserTwoFactor: vi.fn().mockResolvedValue(undefined),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    await TestBed.inject(ResendEmailConfirmationUseCase).execute('user-1');
    await TestBed.inject(ConfirmUserEmailUseCase).execute('user-1');
    await TestBed.inject(RevokeUserSessionsUseCase).execute('user-1');
    await TestBed.inject(DisableUserTwoFactorUseCase).execute('user-1');

    expect(repository.resendEmailConfirmation).toHaveBeenCalledWith('user-1');
    expect(repository.confirmUserEmail).toHaveBeenCalledWith('user-1');
    expect(repository.revokeUserSessions).toHaveBeenCalledWith('user-1');
    expect(repository.disableUserTwoFactor).toHaveBeenCalledWith('user-1');
  });
});
