import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type CreateClientInput,
  type CreateClientResult,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class CreateClientUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(input: CreateClientInput): Promise<CreateClientResult> {
    return this.repository.createClient(input);
  }
}
