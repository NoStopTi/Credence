import { createConnectionSelector } from './use-connection-string';

/**
 * API base URL of each environment. Empty means same origin: in development the CLI proxy
 * (proxy.<env>.conf.json) forwards to that environment's API; when deployed, the reverse proxy does.
 */
export const connection = createConnectionSelector<string>({ DEV: '', HOM: '', PRO: '' });
