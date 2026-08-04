import { TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { vi } from 'vitest';
import { AccountFacade } from './account.facade';
import { AuthFacade } from '../../../auth/application/facade/auth.facade';

describe('AccountFacade', () => {
  let authFacade: {
    session: ReturnType<typeof signal>;
    setupTwoFactor: ReturnType<typeof vi.fn>;
    confirmTwoFactor: ReturnType<typeof vi.fn>;
    disableTwoFactor: ReturnType<typeof vi.fn>;
  };
  let facade: AccountFacade;

  beforeEach(() => {
    authFacade = {
      session: signal({ userId: '1', email: 'a@x.com', name: 'A' }),
      setupTwoFactor: vi.fn().mockResolvedValue({ secret: 'S', qrCodeUri: 'otpauth://x' }),
      confirmTwoFactor: vi.fn().mockResolvedValue(undefined),
      disableTwoFactor: vi.fn().mockResolvedValue(undefined),
    };
    TestBed.configureTestingModule({ providers: [{ provide: AuthFacade, useValue: authFacade }] });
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
});
