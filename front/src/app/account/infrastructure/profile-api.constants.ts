/**
 * Caminhos da API de autoatendimento.
 * Espelha back/Credence.Api/Endpoints/ProfileEndpointConst.cs — keep both in sync.
 */
export const PROFILE_API = {
  profile: '/v1/me',
  password: '/v1/me/password',
  logout: '/v1/me/logout',
} as const;
