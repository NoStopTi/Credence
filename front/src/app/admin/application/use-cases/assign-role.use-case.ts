import { inject, Injectable } from '@angular/core';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class AssignRoleUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(userId: string, roleId: string): Promise<void> {
    return this.repository.assignRole(userId, roleId);
  }
}
