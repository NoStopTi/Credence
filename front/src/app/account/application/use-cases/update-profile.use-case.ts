import { inject, Injectable } from '@angular/core';
import {
  PROFILE_REPOSITORY,
  type UpdateProfileResult,
} from '../../domain/repositories/profile.repository';

@Injectable({ providedIn: 'root' })
export class UpdateProfileUseCase {
  private readonly repository = inject(PROFILE_REPOSITORY);

  execute(name: string): Promise<UpdateProfileResult> {
    return this.repository.updateProfile(name);
  }
}
