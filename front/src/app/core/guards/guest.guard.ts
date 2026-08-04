import { inject } from '@angular/core';
import { Router, type CanActivateFn } from '@angular/router';
import { AuthFacade } from '../../auth/application/facade/auth.facade';

/** Impede acesso a telas de auth (login/registro) por quem já está logado. */
export const guestGuard: CanActivateFn = () => {
  const authFacade = inject(AuthFacade);
  const router = inject(Router);

  if (!authFacade.isAuthenticated()) {
    return true;
  }
  return router.createUrlTree(['/account']);
};
