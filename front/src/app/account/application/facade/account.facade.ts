import { inject, Injectable } from '@angular/core';
import { AuthFacade } from '../../../auth/application/facade/auth.facade';
import type { TwoFactorSetup } from '../../../auth/domain/models/session.model';

/**
 * Ponto de entrada da Presentation de account/ para operações de sessão e
 * segurança da conta. Delega para AuthFacade (auth/ é o bounded context
 * dono da sessão) em vez de duplicar os use cases de 2FA.
 */
@Injectable({ providedIn: 'root' })
export class AccountFacade {
  private readonly authFacade = inject(AuthFacade);

  readonly session = this.authFacade.session;

  setupTwoFactor(): Promise<TwoFactorSetup> {
    return this.authFacade.setupTwoFactor();
  }

  confirmTwoFactor(secret: string, code: string): Promise<void> {
    return this.authFacade.confirmTwoFactor(secret, code);
  }

  disableTwoFactor(code: string): Promise<void> {
    return this.authFacade.disableTwoFactor(code);
  }
}
