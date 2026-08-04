/** DTOs espelham exatamente o corpo JSON trocado com a API — não usar fora de infrastructure/. */

export interface RegisterRequestDto {
  readonly name: string;
  readonly email: string;
  readonly password: string;
}

export interface RegisterResponseDto {
  readonly userId: string;
  readonly email: string;
  readonly name: string;
}

export interface LoginRequestDto {
  readonly email: string;
  readonly password: string;
}

export interface UserTokenDto {
  readonly accessToken: string;
  readonly refreshToken: string;
  readonly expiresAt: string;
}

export interface LoginResponseDto {
  readonly userId: string;
  readonly email: string;
  readonly name: string;
  readonly token: UserTokenDto | null;
  readonly requiresTwoFactor: boolean;
  readonly twoFactorTemporaryToken: string | null;
}

export interface ConfirmEmailRequestDto {
  readonly token: string;
}

export interface RefreshRequestDto {
  readonly token: string;
}

export interface RefreshResponseDto {
  readonly token: UserTokenDto;
}

export interface PasswordResetRequestDto {
  readonly email: string;
}

export interface PasswordResetDto {
  readonly token: string;
  readonly newPassword: string;
}

export interface TwoFactorSetupResponseDto {
  readonly secret: string;
  readonly qrCodeUri: string;
}

export interface TwoFactorConfirmRequestDto {
  readonly secret: string;
  readonly code: string;
}

export interface TwoFactorVerifyRequestDto {
  readonly userId: string;
  readonly temporaryToken: string;
  readonly code: string;
}

export interface TwoFactorDisableRequestDto {
  readonly code: string;
}

export interface MessageResponseDto {
  readonly message: string;
}

export interface ApiErrorResponseDto {
  readonly statusCode: number;
  readonly message: string;
}
