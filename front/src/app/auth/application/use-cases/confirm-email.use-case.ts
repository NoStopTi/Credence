import { inject, Injectable } from '@angular/core';
import { AUTH_REPOSITORY } from '../../domain/repositories/auth.repository';

@Injectable({ providedIn: 'root' })
export class ConfirmEmailUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(token: string): Promise<void> {
    return this.repository.confirmEmail(token);
  }
}
