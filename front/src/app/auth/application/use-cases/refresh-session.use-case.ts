import { inject, Injectable } from '@angular/core';
import { AUTH_REPOSITORY } from '../../domain/repositories/auth.repository';
import type { AuthTokens } from '../../domain/models/tokens.model';

@Injectable({ providedIn: 'root' })
export class RefreshSessionUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(refreshToken: string): Promise<AuthTokens> {
    return this.repository.refresh(refreshToken);
  }
}
