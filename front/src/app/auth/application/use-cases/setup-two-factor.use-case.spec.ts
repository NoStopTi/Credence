import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { SetupTwoFactorUseCase } from './setup-two-factor.use-case';
import { AUTH_REPOSITORY, type AuthRepository } from '../../domain/repositories/auth.repository';

describe('SetupTwoFactorUseCase', () => {
  it('delega para o repositório e retorna secret/qrCodeUri', async () => {
    const setup = { secret: 'SECRET', qrCodeUri: 'otpauth://totp/x' };
    const repository: Partial<AuthRepository> = {
      setupTwoFactor: vi.fn().mockResolvedValue(setup),
    };
    TestBed.configureTestingModule({
      providers: [{ provide: AUTH_REPOSITORY, useValue: repository }],
    });

    const result = await TestBed.inject(SetupTwoFactorUseCase).execute();

    expect(repository.setupTwoFactor).toHaveBeenCalled();
    expect(result).toEqual(setup);
  });
});
