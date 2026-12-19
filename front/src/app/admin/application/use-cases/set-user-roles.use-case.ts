import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type SetUserRolesResult,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class SetUserRolesUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(userId: string, roleIds: readonly string[]): Promise<SetUserRolesResult> {
    return this.repository.setUserRoles(userId, roleIds);
  }
}
