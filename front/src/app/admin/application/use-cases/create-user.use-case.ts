import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type CreateUserInput,
  type CreateUserResult,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class CreateUserUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(input: CreateUserInput): Promise<CreateUserResult> {
    return this.repository.createUser(input);
  }
}
