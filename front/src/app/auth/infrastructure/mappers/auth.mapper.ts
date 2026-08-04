import type { AuthTokens } from '../../domain/models/tokens.model';
import type { LoginResult, TwoFactorSetup } from '../../domain/models/session.model';
import type { RegisterResult } from '../../domain/repositories/auth.repository';
import type {
  LoginResponseDto,
  RegisterResponseDto,
  TwoFactorSetupResponseDto,
  UserTokenDto,
} from '../dtos/auth.dto';

export function toRegisterResult(dto: RegisterResponseDto): RegisterResult {
  return { userId: dto.userId, email: dto.email, name: dto.name };
}

export function toAuthTokens(dto: UserTokenDto): AuthTokens {
  return { accessToken: dto.accessToken, refreshToken: dto.refreshToken, expiresAt: dto.expiresAt };
}

export function toLoginResult(dto: LoginResponseDto): LoginResult {
  return {
    userId: dto.userId,
    email: dto.email,
    name: dto.name,
    tokens: dto.token ? toAuthTokens(dto.token) : null,
    requiresTwoFactor: dto.requiresTwoFactor,
    twoFactorTemporaryToken: dto.twoFactorTemporaryToken,
  };
}

export function toTwoFactorSetup(dto: TwoFactorSetupResponseDto): TwoFactorSetup {
  return { secret: dto.secret, qrCodeUri: dto.qrCodeUri };
}
