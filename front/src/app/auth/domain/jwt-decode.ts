import type { Session } from './models/session.model';

interface AccessTokenClaims {
  readonly sub: string;
  readonly email: string;
  readonly name: string;
  readonly exp: number;
  /** Claim "permission": string único quando há 1 permissão, array quando há mais de uma. */
  readonly permission?: string | readonly string[];
}

/**
 * Decodifica o payload de um JWT sem validar assinatura (a validação já
 * aconteceu no backend). Usado apenas para reconstruir a sessão local
 * (userId/email/name/permissions) a partir do access token, já que a API
 * não expõe um endpoint GET /me.
 */
export function decodeAccessTokenClaims(accessToken: string): AccessTokenClaims {
  const payload = accessToken.split('.')[1];
  if (!payload) {
    throw new Error('Access token inválido: payload ausente.');
  }
  const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
  const json = atob(base64);
  return JSON.parse(json) as AccessTokenClaims;
}

export function sessionFromAccessToken(accessToken: string): Session {
  const claims = decodeAccessTokenClaims(accessToken);
  const permissions = claims.permission
    ? Array.isArray(claims.permission)
      ? claims.permission
      : [claims.permission]
    : [];
  return { userId: claims.sub, email: claims.email, name: claims.name, permissions };
}

export function isAccessTokenExpired(accessToken: string): boolean {
  const claims = decodeAccessTokenClaims(accessToken);
  return Date.now() >= claims.exp * 1000;
}
