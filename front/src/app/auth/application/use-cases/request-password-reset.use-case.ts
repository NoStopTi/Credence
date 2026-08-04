import { inject, Injectable } from '@angular/core';
import { AUTH_REPOSITORY } from '../../domain/repositories/auth.repository';

@Injectable({ providedIn: 'root' })
export class RequestPasswordResetUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(email: string): Promise<void> {
    return this.repository.requestPasswordReset(email);
  }
}
