import {
  decodeAccessTokenClaims,
  isAccessTokenExpired,
  sessionFromAccessToken,
} from './jwt-decode';

function buildFakeJwt(payload: Record<string, unknown>): string {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const body = btoa(JSON.stringify(payload));
  return `${header}.${body}.fake-signature`;
}

describe('jwt-decode', () => {
  const claims = {
    sub: 'user-123',
    email: 'ana@example.com',
    name: 'Ana',
    exp: Math.floor(Date.now() / 1000) + 3600,
  };

  it('decodeAccessTokenClaims extrai o payload do JWT', () => {
    const token = buildFakeJwt(claims);
    expect(decodeAccessTokenClaims(token)).toEqual(claims);
  });

  it('decodeAccessTokenClaims lança erro quando não há payload', () => {
    expect(() => decodeAccessTokenClaims('token-sem-ponto')).toThrow();
  });

  it('sessionFromAccessToken monta a sessão a partir das claims', () => {
    const token = buildFakeJwt(claims);
    expect(sessionFromAccessToken(token)).toEqual({
      userId: 'user-123',
      email: 'ana@example.com',
      name: 'Ana',
      permissions: [],
    });
  });

  it('sessionFromAccessToken normaliza a claim "permission" de string única para array', () => {
    const token = buildFakeJwt({ ...claims, permission: 'identity.admin' });
    expect(sessionFromAccessToken(token).permissions).toEqual(['identity.admin']);
  });

  it('sessionFromAccessToken mantém a claim "permission" quando já é array', () => {
    const token = buildFakeJwt({ ...claims, permission: ['identity.admin', 'uploads.manage'] });
    expect(sessionFromAccessToken(token).permissions).toEqual(['identity.admin', 'uploads.manage']);
  });

  it('isAccessTokenExpired retorna false para um token ainda válido', () => {
    const token = buildFakeJwt(claims);
    expect(isAccessTokenExpired(token)).toBe(false);
  });

  it('isAccessTokenExpired retorna true para um token expirado', () => {
    const expiredToken = buildFakeJwt({ ...claims, exp: Math.floor(Date.now() / 1000) - 10 });
    expect(isAccessTokenExpired(expiredToken)).toBe(true);
  });
});
