import { registerLocaleData } from '@angular/common';
import localePt from '@angular/common/locales/pt';
import {
  ApplicationConfig,
  inject,
  LOCALE_ID,
  provideAppInitializer,
  provideBrowserGlobalErrorListeners,
} from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter, withComponentInputBinding } from '@angular/router';

import { routes } from './app.routes';
import { LOCALE } from './core/config/locale.constants';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { AuthFacade } from './auth/application/facade/auth.facade';
import { AUTH_REPOSITORY } from './auth/domain/repositories/auth.repository';
import { HttpAuthRepository } from './auth/infrastructure/repositories/http-auth.repository';
import { ADMIN_REPOSITORY } from './admin/domain/repositories/admin.repository';
import { PROFILE_REPOSITORY } from './account/domain/repositories/profile.repository';
import { HttpProfileRepository } from './account/infrastructure/repositories/http-profile.repository';
import { HttpAdminRepository } from './admin/infrastructure/repositories/http-admin.repository';

registerLocaleData(localePt, LOCALE);

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    { provide: LOCALE_ID, useValue: LOCALE },
    provideRouter(routes, withComponentInputBinding()),
    provideHttpClient(withInterceptors([authInterceptor])),
    provideAppInitializer(() => inject(AuthFacade).bootstrap()),
    { provide: AUTH_REPOSITORY, useClass: HttpAuthRepository },
    { provide: ADMIN_REPOSITORY, useClass: HttpAdminRepository },
    { provide: PROFILE_REPOSITORY, useClass: HttpProfileRepository },
  ],
};
