import { registerLocaleData } from '@angular/common';
import localePt from '@angular/common/locales/pt';
import type { Provider } from '@angular/core';
import { API_BASE_URL } from './app/core/config/api-base-url.token';
import { LOCALE } from './app/core/config/locale.constants';

// Specs do not run app.config.ts either, and the date pipes need the locale data.
registerLocaleData(localePt, LOCALE);

// Specs do not run main.ts, so no environment is selected: every test gets the same-origin base.
const testProviders: Provider[] = [{ provide: API_BASE_URL, useValue: '' }];

export default testProviders;
