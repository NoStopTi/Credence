/**
 * Caminhos da API de administração.
 * Espelha back/SkeletonApp.Api/Endpoints/{AdminEndpointConst,RoleEndpointConst,ClientEndpointConst,
 * PermissionEndpointConst}.cs — keep both in sync.
 */
export const ADMIN_API = {
  users: '/v1/admin/users',
  roles: '/v1/admin/roles',
  clients: '/v1/admin/clients',
  permissions: '/v1/admin/permissions',
} as const;

export const ADMIN_API_SEGMENTS = {
  roles: 'roles',
  lock: 'lock',
  unlock: 'unlock',
  passwordReset: 'password/reset',
  resendConfirmation: 'email/resend-confirmation',
  confirmEmail: 'email/confirm',
  revokeSessions: 'sessions/revoke',
  twoFactor: 'two-factor',
  revoke: 'revoke',
  reactivate: 'reactivate',
  rotateSecret: 'secret/rotate',
} as const;

export const ADMIN_API_QUERY = {
  search: 'search',
  roleId: 'roleId',
  page: 'page',
  pageSize: 'pageSize',
} as const;
