import { inject, Injectable } from '@angular/core';
import { PROFILE_REPOSITORY, type Profile } from '../../domain/repositories/profile.repository';

@Injectable({ providedIn: 'root' })
export class GetProfileUseCase {
  private readonly repository = inject(PROFILE_REPOSITORY);

  execute(): Promise<Profile> {
    return this.repository.getProfile();
  }
}
