import { inject } from '@angular/core';
import { Router, type CanActivateFn } from '@angular/router';
import { AuthFacade } from '../../auth/application/facade/auth.facade';

/** Protege /admin: exige sessão ativa E a permissão identity.admin. */
export const adminGuard: CanActivateFn = () => {
  const authFacade = inject(AuthFacade);
  const router = inject(Router);

  if (!authFacade.isAuthenticated()) {
    return router.createUrlTree(['/auth/login']);
  }
  if (!authFacade.isAdmin()) {
    return router.createUrlTree(['/account']);
  }
  return true;
};
