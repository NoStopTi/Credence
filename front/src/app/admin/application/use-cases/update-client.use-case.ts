import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type UpdateClientInput,
  type UpdateClientResult,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class UpdateClientUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(id: string, input: UpdateClientInput): Promise<UpdateClientResult> {
    return this.repository.updateClient(id, input);
  }
}
