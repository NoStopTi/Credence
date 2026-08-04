import { inject } from '@angular/core';
import { Router, type CanActivateFn } from '@angular/router';
import { AuthFacade } from '../../auth/application/facade/auth.facade';

/** Protege rotas que exigem sessão ativa (ex. /account, /admin). */
export const authGuard: CanActivateFn = () => {
  const authFacade = inject(AuthFacade);
  const router = inject(Router);

  if (authFacade.isAuthenticated()) {
    return true;
  }
  return router.createUrlTree(['/auth/login']);
};
