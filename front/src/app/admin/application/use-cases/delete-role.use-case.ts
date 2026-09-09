import { inject, Injectable } from '@angular/core';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class DeleteRoleUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(roleId: string): Promise<void> {
    return this.repository.deleteRole(roleId);
  }
}
