import { inject, Injectable } from '@angular/core';
import { ADMIN_REPOSITORY, type PermissionItem } from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class ListPermissionsUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(): Promise<readonly PermissionItem[]> {
    return this.repository.listPermissions();
  }
}
