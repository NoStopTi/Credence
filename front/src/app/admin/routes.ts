import { Routes } from '@angular/router';

export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./presentation/page/admin-users.page').then((m) => m.AdminUsersPage),
  },
  {
    path: 'roles',
    loadComponent: () =>
      import('./presentation/page/admin-roles.page').then((m) => m.AdminRolesPage),
  },
  {
    path: 'clients',
    loadComponent: () =>
      import('./presentation/page/admin-clients.page').then((m) => m.AdminClientsPage),
  },
];
