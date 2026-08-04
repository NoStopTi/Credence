import { inject, Injectable } from '@angular/core';
import { ADMIN_REPOSITORY, type RoleListItem } from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class ListRolesUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(): Promise<readonly RoleListItem[]> {
    return this.repository.listRoles();
  }
}
