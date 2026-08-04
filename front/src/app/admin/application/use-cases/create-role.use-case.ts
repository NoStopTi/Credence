import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type CreateRoleInput,
  type CreateRoleResult,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class CreateRoleUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(input: CreateRoleInput): Promise<CreateRoleResult> {
    return this.repository.createRole(input);
  }
}
