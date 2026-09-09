import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import type { AuthTokens } from '../../domain/models/tokens.model';
import type { LoginResult, TwoFactorSetup } from '../../domain/models/session.model';
import type {
  AuthRepository,
  LoginInput,
  RegisterInput,
  RegisterResult,
  VerifyTwoFactorInput,
} from '../../domain/repositories/auth.repository';
import type {
  LoginResponseDto,
  MessageResponseDto,
  RefreshResponseDto,
  RegisterResponseDto,
  TwoFactorSetupResponseDto,
} from '../dtos/auth.dto';
import {
  toAuthTokens,
  toLoginResult,
  toRegisterResult,
  toTwoFactorSetup,
} from '../mappers/auth.mapper';

@Injectable({ providedIn: 'root' })
export class HttpAuthRepository implements AuthRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  async register(input: RegisterInput): Promise<RegisterResult> {
    const dto = await firstValueFrom(
      this.http.post<RegisterResponseDto>(`${this.baseUrl}/v1/auth/register`, input),
    );
    return toRegisterResult(dto);
  }

  async login(input: LoginInput): Promise<LoginResult> {
    const dto = await firstValueFrom(
      this.http.post<LoginResponseDto>(`${this.baseUrl}/v1/auth/login`, input),
    );
    return toLoginResult(dto);
  }

  async confirmEmail(token: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(`${this.baseUrl}/v1/auth/confirm-email`, { token }),
    );
  }

  async refresh(refreshToken: string): Promise<AuthTokens> {
    const dto = await firstValueFrom(
      this.http.post<RefreshResponseDto>(`${this.baseUrl}/v1/auth/refresh`, {
        token: refreshToken,
      }),
    );
    return toAuthTokens(dto.token);
  }

  async requestPasswordReset(email: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(`${this.baseUrl}/v1/auth/password/reset-request`, {
        email,
      }),
    );
  }

  async resetPassword(token: string, newPassword: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(`${this.baseUrl}/v1/auth/password/reset`, {
        token,
        newPassword,
      }),
    );
  }

  async setupTwoFactor(): Promise<TwoFactorSetup> {
    const dto = await firstValueFrom(
      this.http.get<TwoFactorSetupResponseDto>(`${this.baseUrl}/v1/auth/two-factor/setup`),
    );
    return toTwoFactorSetup(dto);
  }

  async confirmTwoFactor(secret: string, code: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(`${this.baseUrl}/v1/auth/two-factor/confirm`, {
        secret,
        code,
      }),
    );
  }

  async verifyTwoFactor(input: VerifyTwoFactorInput): Promise<LoginResult> {
    const dto = await firstValueFrom(
      this.http.post<LoginResponseDto>(`${this.baseUrl}/v1/auth/two-factor/verify`, input),
    );
    return toLoginResult(dto);
  }

  async disableTwoFactor(code: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<MessageResponseDto>(`${this.baseUrl}/v1/auth/two-factor/disable`, {
        body: { code },
      }),
    );
  }

  async logout(): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(`${this.baseUrl}/v1/me/logout`, {}),
    );
  }
}
