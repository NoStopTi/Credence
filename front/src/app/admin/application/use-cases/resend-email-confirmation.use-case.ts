import { inject, Injectable } from '@angular/core';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class ResendEmailConfirmationUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(userId: string): Promise<void> {
    return this.repository.resendEmailConfirmation(userId);
  }
}
