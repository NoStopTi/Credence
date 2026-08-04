import { inject, Injectable } from '@angular/core';
import { ADMIN_REPOSITORY, type ClientListItem } from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class ListClientsUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(): Promise<readonly ClientListItem[]> {
    return this.repository.listClients();
  }
}
