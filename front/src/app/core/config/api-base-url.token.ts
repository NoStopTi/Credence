import { InjectionToken } from '@angular/core';
import { connection } from './connection';

/** Base das chamadas de API, do ambiente escolhido em `main.ts`. */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL', {
  providedIn: 'root',
  factory: () => connection.active(),
});
