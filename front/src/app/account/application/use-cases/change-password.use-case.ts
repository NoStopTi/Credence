import { inject, Injectable } from '@angular/core';
import { PROFILE_REPOSITORY } from '../../domain/repositories/profile.repository';

@Injectable({ providedIn: 'root' })
export class ChangePasswordUseCase {
  private readonly repository = inject(PROFILE_REPOSITORY);

  execute(currentPassword: string, newPassword: string): Promise<void> {
    return this.repository.changePassword(currentPassword, newPassword);
  }
}
