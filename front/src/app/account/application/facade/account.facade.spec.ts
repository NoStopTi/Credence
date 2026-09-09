import { TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { vi } from 'vitest';
import { AccountFacade } from './account.facade';
import { AuthFacade } from '../../../auth/application/facade/auth.facade';
import {
  PROFILE_REPOSITORY,
  type ProfileRepository,
} from '../../domain/repositories/profile.repository';

describe('AccountFacade', () => {
  let authFacade: {
    session: ReturnType<typeof signal>;
    setupTwoFactor: ReturnType<typeof vi.fn>;
    confirmTwoFactor: ReturnType<typeof vi.fn>;
    disableTwoFactor: ReturnType<typeof vi.fn>;
    clearSession: ReturnType<typeof vi.fn>;
  };
  let profileRepository: ProfileRepository;
  let facade: AccountFacade;

  beforeEach(() => {
    authFacade = {
      session: signal({ userId: '1', email: 'a@x.com', name: 'A' }),
      setupTwoFactor: vi.fn().mockResolvedValue({ secret: 'S', qrCodeUri: 'otpauth://x' }),
      confirmTwoFactor: vi.fn().mockResolvedValue(undefined),
      disableTwoFactor: vi.fn().mockResolvedValue(undefined),
      clearSession: vi.fn(),
    };
    profileRepository = {
      getProfile: vi.fn().mockResolvedValue({ id: '1', name: 'A' }),
      updateProfile: vi.fn().mockResolvedValue({ userId: '1', name: 'B' }),
      changePassword: vi.fn().mockResolvedValue(undefined),
    } as unknown as ProfileRepository;
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthFacade, useValue: authFacade },
        { provide: PROFILE_REPOSITORY, useValue: profileRepository },
      ],
    });
    facade = TestBed.inject(AccountFacade);
  });

  it('expõe a sessão da AuthFacade', () => {
    expect(facade.session()).toEqual({ userId: '1', email: 'a@x.com', name: 'A' });
  });

  it('setupTwoFactor delega para a AuthFacade', async () => {
    const result = await facade.setupTwoFactor();
    expect(authFacade.setupTwoFactor).toHaveBeenCalled();
    expect(result).toEqual({ secret: 'S', qrCodeUri: 'otpauth://x' });
  });

  it('confirmTwoFactor delega secret/code para a AuthFacade', async () => {
    await facade.confirmTwoFactor('S', '123456');
    expect(authFacade.confirmTwoFactor).toHaveBeenCalledWith('S', '123456');
  });

  it('disableTwoFactor delega code para a AuthFacade', async () => {
    await facade.disableTwoFactor('123456');
    expect(authFacade.disableTwoFactor).toHaveBeenCalledWith('123456');
  });

  it('getProfile delega para o repositório de perfil', async () => {
    await facade.getProfile();
    expect(profileRepository.getProfile).toHaveBeenCalled();
  });

  it('updateProfile repassa o nome', async () => {
    await facade.updateProfile('Ana Maria');
    expect(profileRepository.updateProfile).toHaveBeenCalledWith('Ana Maria');
  });

  it('changePassword troca a senha e derruba a sessão local', async () => {
    await facade.changePassword('atual', 'NovaSenha1!');

    expect(profileRepository.changePassword).toHaveBeenCalledWith('atual', 'NovaSenha1!');
    expect(authFacade.clearSession).toHaveBeenCalled();
  });
});
