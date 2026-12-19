import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type RoleDetail,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class GetRoleUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(roleId: string): Promise<RoleDetail> {
    return this.repository.getRole(roleId);
  }
}
