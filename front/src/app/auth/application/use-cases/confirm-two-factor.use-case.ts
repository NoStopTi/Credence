import { inject, Injectable } from '@angular/core';
import { AUTH_REPOSITORY } from '../../domain/repositories/auth.repository';

@Injectable({ providedIn: 'root' })
export class ConfirmTwoFactorUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(secret: string, code: string): Promise<void> {
    return this.repository.confirmTwoFactor(secret, code);
  }
}
