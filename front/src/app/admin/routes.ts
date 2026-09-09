import { Routes } from '@angular/router';
import { ADMIN_ROUTE_SEGMENTS } from './presentation/admin.constants';

/**
 * A rota de criação (`users/new`) vem antes da de edição (`users/:id`): o roteador casa na
 * ordem declarada, e sem isso "new" seria lido como um id de usuário.
 */
export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./presentation/page/admin-users.page').then((m) => m.AdminUsersPage),
  },
  {
    path: `${ADMIN_ROUTE_SEGMENTS.users}/${ADMIN_ROUTE_SEGMENTS.new}`,
    loadComponent: () =>
      import('./presentation/page/admin-user-form.page').then((m) => m.AdminUserFormPage),
  },
  {
    path: `${ADMIN_ROUTE_SEGMENTS.users}/:${ADMIN_ROUTE_SEGMENTS.idParam}`,
    loadComponent: () =>
      import('./presentation/page/admin-user-form.page').then((m) => m.AdminUserFormPage),
  },
  {
    path: ADMIN_ROUTE_SEGMENTS.roles,
    loadComponent: () =>
      import('./presentation/page/admin-roles.page').then((m) => m.AdminRolesPage),
  },
  {
    path: `${ADMIN_ROUTE_SEGMENTS.roles}/${ADMIN_ROUTE_SEGMENTS.new}`,
    loadComponent: () =>
      import('./presentation/page/admin-role-form.page').then((m) => m.AdminRoleFormPage),
  },
  {
    path: `${ADMIN_ROUTE_SEGMENTS.roles}/:${ADMIN_ROUTE_SEGMENTS.idParam}`,
    loadComponent: () =>
      import('./presentation/page/admin-role-form.page').then((m) => m.AdminRoleFormPage),
  },
  {
    path: ADMIN_ROUTE_SEGMENTS.clients,
    loadComponent: () =>
      import('./presentation/page/admin-clients.page').then((m) => m.AdminClientsPage),
  },
  {
    path: `${ADMIN_ROUTE_SEGMENTS.clients}/${ADMIN_ROUTE_SEGMENTS.new}`,
    loadComponent: () =>
      import('./presentation/page/admin-client-form.page').then((m) => m.AdminClientFormPage),
  },
  {
    path: `${ADMIN_ROUTE_SEGMENTS.clients}/:${ADMIN_ROUTE_SEGMENTS.idParam}`,
    loadComponent: () =>
      import('./presentation/page/admin-client-form.page').then((m) => m.AdminClientFormPage),
  },
];
