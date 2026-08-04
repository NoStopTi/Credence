import { InjectionToken } from '@angular/core';

/**
 * Base relativa das chamadas de API. Vazia por padrão: em dev, o Angular CLI
 * proxy (proxy.conf.json) encaminha /v1 e /health para a API .NET; em
 * produção, assume-se same-origin (API atrás do mesmo domínio/reverse proxy).
 */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL', {
  providedIn: 'root',
  factory: () => '',
});
