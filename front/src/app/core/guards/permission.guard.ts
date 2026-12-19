import { inject } from '@angular/core';
import { Router, type CanActivateFn } from '@angular/router';
import { AuthFacade } from '../../auth/application/facade/auth.facade';

/** Requires an active session and the given permission code. */
export const permissionGuard =
  (permission: string): CanActivateFn =>
  () => {
    const authFacade = inject(AuthFacade);
    const router = inject(Router);

    if (!authFacade.isAuthenticated()) return router.createUrlTree(['/auth/login']);

    return authFacade.hasPermission(permission) || router.createUrlTree(['/account']);
  };
