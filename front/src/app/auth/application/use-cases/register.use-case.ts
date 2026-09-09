import { inject, Injectable } from '@angular/core';
import {
  AUTH_REPOSITORY,
  type RegisterInput,
  type RegisterResult,
} from '../../domain/repositories/auth.repository';

@Injectable({ providedIn: 'root' })
export class RegisterUseCase {
  private readonly repository = inject(AUTH_REPOSITORY);

  execute(input: RegisterInput): Promise<RegisterResult> {
    return this.repository.register(input);
  }
}
