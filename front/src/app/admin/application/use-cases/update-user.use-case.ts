import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type UpdateUserInput,
  type UpdateUserResult,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class UpdateUserUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(userId: string, input: UpdateUserInput): Promise<UpdateUserResult> {
    return this.repository.updateUser(userId, input);
  }
}
