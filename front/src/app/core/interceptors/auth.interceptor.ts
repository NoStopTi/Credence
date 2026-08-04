import { inject } from '@angular/core';
import { HttpErrorResponse, type HttpInterceptorFn } from '@angular/common/http';
import { Router } from '@angular/router';
import { catchError, from, switchMap, throwError } from 'rxjs';
import { AuthFacade } from '../../auth/application/facade/auth.facade';

const REFRESH_URL_FRAGMENT = '/auth/refresh';

/**
 * Anexa o access token em toda requisição autenticada. Em 401, tenta um
 * refresh silencioso e reexecuta a requisição original uma única vez;
 * se o refresh falhar, encerra a sessão e redireciona para o login.
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authFacade = inject(AuthFacade);
  const router = inject(Router);

  const accessToken = authFacade.getAccessToken();
  const authorizedReq = accessToken
    ? req.clone({ setHeaders: { Authorization: `Bearer ${accessToken}` } })
    : req;

  return next(authorizedReq).pipe(
    catchError((error: unknown) => {
      const isUnauthorized = error instanceof HttpErrorResponse && error.status === 401;
      const isRefreshCall = req.url.includes(REFRESH_URL_FRAGMENT);

      if (!isUnauthorized || isRefreshCall || !accessToken) {
        return throwError(() => error);
      }

      return from(authFacade.refreshAccessToken()).pipe(
        switchMap((newAccessToken) => {
          if (!newAccessToken) {
            void router.navigate(['/auth/login']);
            return throwError(() => error);
          }
          const retriedReq = req.clone({
            setHeaders: { Authorization: `Bearer ${newAccessToken}` },
          });
          return next(retriedReq);
        }),
      );
    }),
  );
};
