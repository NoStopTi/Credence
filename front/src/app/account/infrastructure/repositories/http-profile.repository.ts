import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import type {
  Profile,
  ProfileRepository,
  UpdateProfileResult,
} from '../../domain/repositories/profile.repository';
import type {
  ProfileResponseDto,
  UpdateProfileResponseDto,
} from '../dtos/profile.dto';
import { PROFILE_API } from '../profile-api.constants';
import { toProfile, toUpdateProfileResult } from '../mappers/profile.mapper';

interface MessageResponseDto {
  readonly message: string;
}

@Injectable({ providedIn: 'root' })
export class HttpProfileRepository implements ProfileRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  async getProfile(): Promise<Profile> {
    const dto = await firstValueFrom(
      this.http.get<ProfileResponseDto>(`${this.baseUrl}${PROFILE_API.profile}`),
    );
    return toProfile(dto);
  }

  async updateProfile(name: string): Promise<UpdateProfileResult> {
    const dto = await firstValueFrom(
      this.http.put<UpdateProfileResponseDto>(`${this.baseUrl}${PROFILE_API.profile}`, { name }),
    );
    return toUpdateProfileResult(dto);
  }

  async changePassword(currentPassword: string, newPassword: string): Promise<void> {
    await firstValueFrom(
      this.http.put<MessageResponseDto>(`${this.baseUrl}${PROFILE_API.password}`, {
        currentPassword,
        newPassword,
      }),
    );
  }
}
