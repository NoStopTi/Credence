import { inject, Injectable } from '@angular/core';
import {
  AUTH_REPOSITORY,
  type VerifyTwoFactorInput,
} from '../../domain/repositories/auth.repository';
import type { LoginResult } from '../../domain/models/session.model';

@Injectable({ providedIn: 'root' })
export class VerifyTwoFactorUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(input: VerifyTwoFactorInput): Promise<LoginResult> {
    return this.repository.verifyTwoFactor(input);
  }
}
