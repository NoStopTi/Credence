import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type CreateRoleResult,
  type UpdateRoleInput,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class UpdateRoleUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(roleId: string, input: UpdateRoleInput): Promise<CreateRoleResult> {
    return this.repository.updateRole(roleId, input);
  }
}
