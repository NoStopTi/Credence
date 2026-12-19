import type { Provider } from '@angular/core';
import { API_BASE_URL } from './app/core/config/api-base-url.token';

// Specs do not run main.ts, so no environment is selected: every test gets the same-origin base.
const testProviders: Provider[] = [{ provide: API_BASE_URL, useValue: '' }];

export default testProviders;
