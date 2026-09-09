import { inject, Injectable } from '@angular/core';
import { AUTH_REPOSITORY } from '../../domain/repositories/auth.repository';

@Injectable({ providedIn: 'root' })
export class LogoutUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(): Promise<void> {
    return this.repository.logout();
  }
}
