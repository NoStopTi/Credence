import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type ResetUserPasswordInput,
  type ResetUserPasswordResult,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class ResetUserPasswordUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(userId: string, input: ResetUserPasswordInput): Promise<ResetUserPasswordResult> {
    return this.repository.resetUserPassword(userId, input);
  }
}
