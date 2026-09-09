import { inject, Injectable, signal } from '@angular/core';
import { AuthFacade } from '../../../auth/application/facade/auth.facade';
import type { TwoFactorSetup } from '../../../auth/domain/models/session.model';
import type { Profile, UpdateProfileResult } from '../../domain/repositories/profile.repository';
import { ChangePasswordUseCase } from '../use-cases/change-password.use-case';
import { GetProfileUseCase } from '../use-cases/get-profile.use-case';
import { UpdateProfileUseCase } from '../use-cases/update-profile.use-case';

/**
 * Ponto de entrada da Presentation de account/. As operações de sessão e 2FA delegam para
 * AuthFacade (auth/ é o bounded context dono da sessão) em vez de duplicar os use cases;
 * o que é do cadastro do próprio usuário — perfil e senha — tem use cases próprios aqui.
 */
@Injectable({ providedIn: 'root' })
export class AccountFacade {
  private readonly authFacade = inject(AuthFacade);
  private readonly getProfileUseCase = inject(GetProfileUseCase);
  private readonly updateProfileUseCase = inject(UpdateProfileUseCase);
  private readonly changePasswordUseCase = inject(ChangePasswordUseCase);

  private readonly _isLoading = signal(false);
  readonly isLoading = this._isLoading.asReadonly();

  readonly session = this.authFacade.session;

  getProfile(): Promise<Profile> {
    return this.track(() => this.getProfileUseCase.execute());
  }

  updateProfile(name: string): Promise<UpdateProfileResult> {
    return this.track(() => this.updateProfileUseCase.execute(name));
  }

  /**
   * O backend revoga o refresh token ao trocar a senha, então a sessão local também precisa
   * cair — se não, o próximo refresh falharia e o usuário veria um logout inexplicado.
   */
  async changePassword(currentPassword: string, newPassword: string): Promise<void> {
    await this.track(() => this.changePasswordUseCase.execute(currentPassword, newPassword));
    this.authFacade.clearSession();
  }

  setupTwoFactor(): Promise<TwoFactorSetup> {
    return this.authFacade.setupTwoFactor();
  }

  confirmTwoFactor(secret: string, code: string): Promise<void> {
    return this.authFacade.confirmTwoFactor(secret, code);
  }

  disableTwoFactor(code: string): Promise<void> {
    return this.authFacade.disableTwoFactor(code);
  }

  private async track<T>(operation: () => Promise<T>): Promise<T> {
    this._isLoading.set(true);
    try {
      return await operation();
    } finally {
      this._isLoading.set(false);
    }
  }
}
