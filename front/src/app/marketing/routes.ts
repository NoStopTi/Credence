import { Routes } from '@angular/router';

export const MARKETING_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./presentation/page/home.page').then((m) => m.HomePage),
  },
];
