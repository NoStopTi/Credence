import { inject, Injectable } from '@angular/core';
import { ADMIN_REPOSITORY, type ListUsersResult } from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class ListUsersUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(
    search: string | null,
    roleId: string | null,
    page: number,
    pageSize: number,
  ): Promise<ListUsersResult> {
    return this.repository.listUsers(search, roleId, page, pageSize);
  }
}
