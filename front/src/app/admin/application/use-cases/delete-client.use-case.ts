import { inject, Injectable } from '@angular/core';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class DeleteClientUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(id: string): Promise<void> {
    return this.repository.deleteClient(id);
  }
}
