import { inject, Injectable } from '@angular/core';
import {
  ADMIN_REPOSITORY,
  type UserDetail,
} from '../../domain/repositories/admin.repository';

@Injectable({ providedIn: 'root' })
export class GetUserUseCase {
  private readonly repository = inject(ADMIN_REPOSITORY);

  execute(userId: string): Promise<UserDetail> {
    return this.repository.getUser(userId);
  }
}
