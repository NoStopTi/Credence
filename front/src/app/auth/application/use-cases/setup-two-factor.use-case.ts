import { inject, Injectable } from '@angular/core';
import { AUTH_REPOSITORY } from '../../domain/repositories/auth.repository';
import type { TwoFactorSetup } from '../../domain/models/session.model';

@Injectable({ providedIn: 'root' })
export class SetupTwoFactorUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(): Promise<TwoFactorSetup> {
    return this.repository.setupTwoFactor();
  }
}
