import { inject, Injectable } from '@angular/core';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class RevokeClientUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(clientId: string): Promise<void> {
    return this.repository.revokeClient(clientId);
  }
}
