import { Routes } from '@angular/router';

export const ACCOUNT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./presentation/page/dashboard.page').then((m) => m.DashboardPage),
  },
  {
    path: 'security',
    loadComponent: () => import('./presentation/page/security.page').then((m) => m.SecurityPage),
  },
];
