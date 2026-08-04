import { inject, Injectable } from '@angular/core';
import { AUTH_REPOSITORY } from '../../domain/repositories/auth.repository';

@Injectable({ providedIn: 'root' })
export class ResetPasswordUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(token: string, newPassword: string): Promise<void> {
    return this.repository.resetPassword(token, newPassword);
  }
}
