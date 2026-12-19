/**
 * Texto de UI, rotas e classes da área da conta do próprio usuário. Fonte única — nenhum
 * literal solto nos componentes ou templates de account/ (regra 6 do CLAUDE.md).
 */

export const ACCOUNT_ROUTES_PATH = {
  dashboard: '/account',
  profile: '/account/profile',
  security: '/account/security',
} as const;

export const ACCOUNT_ROUTE_SEGMENTS = {
  profile: 'profile',
  security: 'security',
} as const;

export const ACCOUNT_NAV_LABELS = {
  dashboard: 'Painel',
  profile: 'Meus dados',
  security: 'Segurança',
} as const;

/**
 * Limites de senha do backend.
 * Espelha back/SkeletonApp.Domain/UserContext/Constants/UserConst.cs — keep both in sync.
 */
export const ACCOUNT_FIELD_LIMITS = {
  nameMin: 2,
  nameMax: 100,
  passwordMin: 8,
  passwordMax: 128,
} as const;

export const ACCOUNT_PASSWORD_COMPLEXITY_PATTERN =
  /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$/;

export const PROFILE_LABELS = {
  title: 'Meus dados',
  identification: 'Identificação',
  name: 'Nome',
  email: 'E-mail',
  emailHint: 'O e-mail é a sua credencial de acesso: só um administrador pode alterá-lo.',
  save: 'Salvar',
  savedMessage: 'Dados atualizados com sucesso.',
  nameRequired: 'Informe seu nome.',
  nameMin: 'O nome deve ter ao menos 2 caracteres.',
  nameMax: 'O nome deve ter no máximo 100 caracteres.',

  access: 'Acesso',
  rolesLabel: 'Papéis',
  permissionsLabel: 'Permissões',
  noRoles: 'Você ainda não tem nenhum papel atribuído.',
  noPermissions: 'Você ainda não tem nenhuma permissão.',
  emailConfirmedLabel: 'E-mail confirmado',
  twoFactorLabel: 'Dois fatores',
  passwordExpiresLabel: 'Senha expira em',
  passwordExpiredLabel: 'Senha expirada',
  createdAtLabel: 'Conta criada em',
  lastLoginLabel: 'Último acesso',
  never: 'Nunca',
  yes: 'Sim',
  no: 'Não',

  passwordSection: 'Alterar senha',
  currentPassword: 'Senha atual',
  newPassword: 'Nova senha',
  confirmPassword: 'Confirmar nova senha',
  changePassword: 'Alterar senha',
  currentPasswordRequired: 'Informe a senha atual.',
  newPasswordRequired: 'Informe a nova senha.',
  newPasswordMin: 'A senha deve ter ao menos 8 caracteres.',
  newPasswordMax: 'A senha deve ter no máximo 128 caracteres.',
  newPasswordComplexity:
    'A senha deve conter maiúscula, minúscula, número e caractere especial.',
  confirmPasswordRequired: 'Confirme a nova senha.',
  passwordMismatch: 'As senhas não coincidem.',
  passwordChangedMessage: 'Senha alterada com sucesso. Faça login novamente.',
} as const;

export const ACCOUNT_PAGE_CLASS = 'mx-auto max-w-4xl px-4 py-12 sm:px-6';
export const ACCOUNT_TITLE_CLASS = 'text-2xl font-semibold text-text sm:text-3xl';
export const ACCOUNT_SECTION_CLASS = 'mt-8 rounded-2xl bg-bg-subtle p-4 sm:p-6';
export const ACCOUNT_LABEL_CLASS = 'block text-sm font-medium text-text';

export const ACCOUNT_INPUT_CLASS =
  'mt-1 w-full rounded-xl border border-border bg-bg px-3 py-2 text-text ' +
  'focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/30';

export const ACCOUNT_PRIMARY_BUTTON_CLASS =
  'inline-flex min-h-11 items-center rounded-xl bg-primary px-4 text-sm font-semibold text-on-primary ' +
  'transition hover:bg-primary-hover disabled:cursor-not-allowed disabled:opacity-60';

export const ACCOUNT_ERROR_CLASS =
  'mt-4 rounded-lg border border-error/30 bg-error/10 p-3 text-sm text-error';

export const ACCOUNT_SUCCESS_CLASS =
  'mt-4 rounded-lg border border-success/30 bg-success/10 p-3 text-sm text-success';

export const ACCOUNT_FIELD_ERROR_CLASS = 'mt-1 text-xs text-error';

export const ACCOUNT_BADGE_CLASS = 'rounded-full bg-bg px-2 py-1 text-xs text-text';
