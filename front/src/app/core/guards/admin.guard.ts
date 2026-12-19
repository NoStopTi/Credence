import { IDENTITY_ADMIN_PERMISSION } from '../../auth/domain/permissions.const';
import { permissionGuard } from './permission.guard';

/** Protege /admin: exige sessão ativa E a permissão identity.admin. */
export const adminGuard = permissionGuard(IDENTITY_ADMIN_PERMISSION);
