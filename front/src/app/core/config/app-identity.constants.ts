/** System identity. The only place in the front-end code that knows the system name. */
export const APP_IDENTITY = {
  name: 'Nome do Sistema',
  tagline: 'Acesso seguro',
} as const;

/** Prefix of every browser storage key, so two systems on the same domain never collide. */
export const STORAGE_PREFIX = 'skeleton-app';
