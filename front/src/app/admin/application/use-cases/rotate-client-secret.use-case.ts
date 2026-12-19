import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type RotateClientSecretResult,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class RotateClientSecretUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(id: string): Promise<RotateClientSecretResult> {
    return this.repository.rotateClientSecret(id);
  }
}
