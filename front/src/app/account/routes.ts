import { Routes } from '@angular/router';
import { ACCOUNT_ROUTE_SEGMENTS } from './presentation/account.constants';

export const ACCOUNT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./presentation/page/dashboard.page').then((m) => m.DashboardPage),
  },
  {
    path: ACCOUNT_ROUTE_SEGMENTS.profile,
    loadComponent: () => import('./presentation/page/profile.page').then((m) => m.ProfilePage),
  },
  {
    path: ACCOUNT_ROUTE_SEGMENTS.security,
    loadComponent: () => import('./presentation/page/security.page').then((m) => m.SecurityPage),
  },
];
