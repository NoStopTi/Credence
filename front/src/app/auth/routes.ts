import { Routes } from '@angular/router';
import { guestGuard } from '../core/guards/guest.guard';

export const AUTH_ROUTES: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./presentation/page/login.page').then((m) => m.LoginPage),
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () => import('./presentation/page/register.page').then((m) => m.RegisterPage),
  },
  {
    path: 'confirm-email',
    loadComponent: () =>
      import('./presentation/page/confirm-email.page').then((m) => m.ConfirmEmailPage),
  },
  {
    path: 'forgot-password',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./presentation/page/forgot-password.page').then((m) => m.ForgotPasswordPage),
  },
  {
    path: 'reset-password',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./presentation/page/reset-password.page').then((m) => m.ResetPasswordPage),
  },
  {
    path: 'two-factor-verify',
    loadComponent: () =>
      import('./presentation/page/two-factor-verify.page').then((m) => m.TwoFactorVerifyPage),
  },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
];
