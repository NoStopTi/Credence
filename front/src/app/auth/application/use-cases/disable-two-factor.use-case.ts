import { inject, Injectable } from '@angular/core';
import { AUTH_REPOSITORY } from '../../domain/repositories/auth.repository';

@Injectable({ providedIn: 'root' })
export class DisableTwoFactorUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(code: string): Promise<void> {
    return this.repository.disableTwoFactor(code);
  }
}
