import { inject, Injectable } from '@angular/core';
import { AUTH_REPOSITORY, type LoginInput } from '../../domain/repositories/auth.repository';
import type { LoginResult } from '../../domain/models/session.model';

@Injectable({ providedIn: 'root' })
export class LoginUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(input: LoginInput): Promise<LoginResult> {
    return this.repository.login(input);
  }
}
