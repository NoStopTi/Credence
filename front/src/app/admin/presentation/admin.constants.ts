/**
 * Texto de UI, rotas e classes da área de administração. Fonte única — nenhum literal solto
 * nos componentes ou templates de admin/ (regra 6 do CLAUDE.md).
 */

export const ADMIN_ROUTES_PATH = {
  users: '/admin',
  newUser: '/admin/users/new',
  user: (id: string) => `/admin/users/${id}`,
  roles: '/admin/roles',
  newRole: '/admin/roles/new',
  role: (id: string) => `/admin/roles/${id}`,
  clients: '/admin/clients',
  newClient: '/admin/clients/new',
  client: (id: string) => `/admin/clients/${id}`,
} as const;

export const ADMIN_ROUTE_SEGMENTS = {
  users: 'users',
  roles: 'roles',
  clients: 'clients',
  new: 'new',
  idParam: 'id',
} as const;

/**
 * Nome do papel semeado com todas as permissões.
 * Espelha back/SkeletonApp.Domain/UserContext/Constants/RoleConst.cs — keep both in sync.
 */
export const PROTECTED_ROLE_NAME = 'Administrator';

export const ADMIN_NAV_LABELS = {
  users: 'Usuários',
  roles: 'Papéis',
  clients: 'Clients',
} as const;

/**
 * Rótulos de UserStatus do backend.
 * Espelha back/SkeletonApp.Domain/UserContext/Enums/UserStatus.cs — keep both in sync.
 */
export const USER_STATUS = {
  active: 'Active',
  temporarilyLocked: 'TemporarilyLocked',
  permanentlyLocked: 'PermanentlyLocked',
} as const;

export const USER_STATUS_LABELS: Readonly<Record<string, string>> = {
  [USER_STATUS.active]: 'Ativo',
  [USER_STATUS.temporarilyLocked]: 'Bloqueado temporariamente',
  [USER_STATUS.permanentlyLocked]: 'Bloqueado',
};

/**
 * Limites de campo do backend.
 * Espelha back/SkeletonApp.Domain/UserContext/Constants/UserConst.cs — keep both in sync.
 */
export const USER_FIELD_LIMITS = {
  nameMin: 2,
  nameMax: 100,
  emailMax: 160,
  passwordMin: 8,
  passwordMax: 128,
  lockReasonMax: 500,
  roleNameMin: 2,
  roleNameMax: 100,
  clientNameMin: 2,
  clientNameMax: 100,
} as const;

/** Espelha UserConst.Paging.DefaultPageSize no backend — keep both in sync. */
export const ADMIN_PAGE_SIZE = 20;

/** Uma página grande o bastante para caber o catálogo inteiro nos seletores de papel. */
export const ROLE_PICKER_PAGE_SIZE = 200;

export const PASSWORD_COMPLEXITY_PATTERN = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$/;

export const ADMIN_USERS_LABELS = {
  title: 'Administração de usuários',
  searchPlaceholder: 'Buscar por nome ou e-mail...',
  countSuffix: 'usuário(s)',
  newUser: 'Novo usuário',
  allRoles: 'Todos os papéis',
  empty: 'Nenhum usuário encontrado.',
  columnName: 'Nome',
  columnEmail: 'E-mail',
  columnStatus: 'Status',
  columnRoles: 'Papéis',
  columnTwoFactor: '2FA',
  columnActions: 'Ações',
  edit: 'Editar',
  lock: 'Bloquear',
  unlock: 'Desbloquear',
  confirm: 'Confirmar',
  cancel: 'Cancelar',
  lockReasonPlaceholder: 'Motivo do bloqueio',
  lockReasonRequired: 'Informe o motivo do bloqueio.',
  yes: 'Sim',
  no: 'Não',
  none: '—',
  previous: 'Anterior',
  next: 'Próxima',
  pagePrefix: 'Página',
  pageSeparator: 'de',
  emailPending: 'E-mail pendente',
} as const;

export const ADMIN_USER_FORM_LABELS = {
  createTitle: 'Novo usuário',
  editTitle: 'Editar usuário',
  backToList: 'Voltar para a lista',
  identification: 'Identificação',
  name: 'Nome',
  email: 'E-mail',
  password: 'Senha',
  passwordHint: 'Deixe em branco para o sistema gerar uma senha temporária.',
  confirmEmail: 'Marcar o e-mail como confirmado (não envia link de confirmação)',
  roles: 'Papéis',
  rolesHint: 'As permissões do usuário são a união das permissões dos papéis marcados.',
  noRoles: 'Nenhum papel cadastrado ainda.',
  permissionCountSuffix: 'permissão(ões)',
  effectivePermissions: 'Permissões efetivas',
  noPermissions: 'Este usuário ainda não tem nenhuma permissão.',
  save: 'Salvar',
  create: 'Criar usuário',
  saveRoles: 'Salvar papéis',
  nameRequired: 'Informe o nome do usuário.',
  nameMin: 'O nome deve ter ao menos 2 caracteres.',
  nameMax: 'O nome deve ter no máximo 100 caracteres.',
  emailRequired: 'Informe o e-mail.',
  emailInvalid: 'Informe um e-mail válido.',
  emailMax: 'O e-mail deve ter no máximo 160 caracteres.',
  passwordMin: 'A senha deve ter ao menos 8 caracteres.',
  passwordMax: 'A senha deve ter no máximo 128 caracteres.',
  passwordComplexity: 'A senha deve conter maiúscula, minúscula, número e caractere especial.',
  createdMessage: 'Usuário criado com sucesso.',
  updatedMessage: 'Dados do usuário salvos com sucesso.',
  emailChangedMessage:
    'O e-mail foi alterado: a sessão do usuário foi encerrada e um novo link de confirmação foi enviado.',
  rolesSavedMessage: 'Papéis do usuário atualizados com sucesso.',
  generatedPasswordLabel: 'Senha temporária gerada',
  generatedPasswordHint: 'Anote agora: ela não pode ser consultada de novo.',
  dangerZone: 'Ações administrativas',
  resetPassword: 'Redefinir senha',
  resetPasswordHint: 'Deixe em branco para gerar uma senha temporária.',
  requireChange: 'Exigir troca no próximo login',
  resendConfirmation: 'Reenviar confirmação de e-mail',
  confirmEmailNow: 'Confirmar e-mail manualmente',
  revokeSessions: 'Encerrar sessões',
  disableTwoFactor: 'Desativar 2FA',
  deleteUser: 'Excluir usuário',
  deleteConfirm: 'Excluir este usuário permanentemente? A ação não pode ser desfeita.',
  confirmDelete: 'Confirmar exclusão',
  cancelDelete: 'Cancelar',
  yes: 'Sim',
  no: 'Não',
  resendConfirmationMessage: 'Link de confirmação reenviado.',
  emailConfirmedMessage: 'E-mail confirmado manualmente.',
  sessionsRevokedMessage: 'Sessões do usuário encerradas.',
  twoFactorDisabledMessage: 'Autenticação de dois fatores desativada para este usuário.',
  passwordResetMessage: 'Senha redefinida com sucesso.',
  deletedMessage: 'Usuário removido com sucesso.',
  summary: 'Situação da conta',
  statusLabel: 'Status',
  emailConfirmedLabel: 'E-mail confirmado',
  twoFactorLabel: 'Dois fatores',
  sessionLabel: 'Sessão ativa',
  passwordExpiresLabel: 'Senha expira em',
  passwordExpiredLabel: 'Senha expirada',
  failedAttemptsLabel: 'Tentativas malsucedidas',
  createdAtLabel: 'Criado em',
  lastLoginLabel: 'Último acesso',
  never: 'Nunca',
} as const;

export const ADMIN_ROLES_LABELS = {
  title: 'Papéis e permissões',
  newRole: 'Novo papel',
  empty: 'Nenhum papel cadastrado.',
  columnName: 'Nome',
  columnPermissions: 'Permissões',
  columnActions: 'Ações',
  permissionCountSuffix: 'permissão(ões)',
  edit: 'Editar',
  delete: 'Excluir',
  protected: 'Protegido',
  deleteConfirm: 'Excluir este papel? Ele precisa não estar atribuído a nenhum usuário.',
  deletedMessage: 'Papel removido com sucesso.',
  confirmDelete: 'Confirmar',
  cancelDelete: 'Cancelar',
} as const;

export const ADMIN_ROLE_FORM_LABELS = {
  createTitle: 'Novo papel',
  editTitle: 'Editar papel',
  backToList: 'Voltar para a lista',
  name: 'Nome do papel',
  nameRequired: 'Informe o nome do papel.',
  nameMin: 'O nome deve ter ao menos 2 caracteres.',
  nameMax: 'O nome deve ter no máximo 100 caracteres.',
  permissions: 'Permissões',
  permissionsRequired: 'Selecione ao menos uma permissão.',
  selectAll: 'Marcar grupo',
  clearAll: 'Desmarcar grupo',
  selectedSuffix: 'selecionada(s)',
  create: 'Criar papel',
  save: 'Salvar',
  createdMessage: 'Papel criado com sucesso.',
  updatedMessage: 'Papel atualizado com sucesso.',
  protectedWarning:
    'O papel de administrador é protegido: ele reúne todas as permissões e não pode ser renomeado nem alterado.',
  assignedUsersPrefix: 'Atribuído a',
  assignedUsersSuffix: 'usuário(s).',
} as const;

export const ADMIN_CLIENTS_LABELS = {
  title: 'Clients machine-to-machine',
  newClient: 'Novo client',
  empty: 'Nenhum client cadastrado.',
  columnName: 'Nome',
  columnClientId: 'ClientId',
  columnStatus: 'Status',
  columnPermissions: 'Permissões',
  columnActions: 'Ações',
  active: 'Ativo',
  revoked: 'Revogado',
  edit: 'Editar',
  revoke: 'Revogar',
  reactivate: 'Reativar',
  delete: 'Excluir',
  rotateSecret: 'Girar secret',
  deleteConfirm: 'Excluir este client permanentemente? A ação não pode ser desfeita.',
  rotateConfirm: 'Gerar um novo secret? O secret atual deixa de funcionar imediatamente.',
  deletedMessage: 'Client removido com sucesso.',
  revokedMessage: 'Client revogado com sucesso.',
  reactivatedMessage: 'Client reativado com sucesso.',
  rotatedMessage: 'Novo secret gerado com sucesso.',
  confirmAction: 'Confirmar',
  cancelAction: 'Cancelar',
} as const;

export const ADMIN_CLIENT_FORM_LABELS = {
  createTitle: 'Novo client',
  editTitle: 'Editar client',
  backToList: 'Voltar para a lista',
  name: 'Nome do client',
  nameRequired: 'Informe o nome do client.',
  nameMin: 'O nome deve ter ao menos 2 caracteres.',
  nameMax: 'O nome deve ter no máximo 100 caracteres.',
  permissions: 'Permissões',
  permissionsRequired: 'Selecione ao menos uma permissão.',
  create: 'Criar client',
  save: 'Salvar',
  createdMessage: 'Client criado com sucesso.',
  updatedMessage: 'Client atualizado com sucesso.',
  clientIdLabel: 'ClientId',
  secretLabel: 'Client secret',
  secretHint: 'Copie agora: este valor não pode ser consultado de novo.',
} as const;

// --- Classes compartilhadas pelas telas de administração ---

export const ADMIN_PAGE_CLASS = 'mx-auto max-w-6xl px-4 py-12 sm:px-6';
export const ADMIN_TITLE_CLASS = 'text-2xl font-semibold text-text sm:text-3xl';
export const ADMIN_SECTION_CLASS = 'mt-8 rounded-2xl bg-bg-subtle p-4 sm:p-6';
export const ADMIN_LABEL_CLASS = 'block text-sm font-medium text-text';

export const ADMIN_INPUT_CLASS =
  'mt-1 w-full rounded-xl border border-border bg-bg px-3 py-2 text-text ' +
  'focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/30';

export const ADMIN_PRIMARY_BUTTON_CLASS =
  'inline-flex min-h-11 items-center rounded-xl bg-primary px-4 text-sm font-semibold text-on-primary ' +
  'transition hover:bg-primary-hover disabled:cursor-not-allowed disabled:opacity-60';

export const ADMIN_SECONDARY_BUTTON_CLASS =
  'inline-flex min-h-11 items-center rounded-xl border border-border px-4 text-sm font-medium ' +
  'text-text transition hover:bg-bg-subtle disabled:cursor-not-allowed disabled:opacity-60';

export const ADMIN_DANGER_BUTTON_CLASS =
  'inline-flex min-h-11 items-center rounded-xl border border-error px-4 text-sm font-medium ' +
  'text-error transition hover:bg-error/10 disabled:cursor-not-allowed disabled:opacity-60';

export const ADMIN_SMALL_BUTTON_CLASS =
  'rounded-lg border border-border px-2 py-1 text-xs font-medium text-text hover:bg-bg';

export const ADMIN_SMALL_DANGER_BUTTON_CLASS =
  'rounded-lg border border-error px-2 py-1 text-xs font-medium text-error hover:bg-error/10 ' +
  'disabled:cursor-not-allowed disabled:opacity-60';

export const ADMIN_ERROR_CLASS =
  'mt-4 rounded-lg border border-error/30 bg-error/10 p-3 text-sm text-error';

export const ADMIN_SUCCESS_CLASS =
  'mt-4 rounded-lg border border-success/30 bg-success/10 p-3 text-sm text-success';

export const ADMIN_FIELD_ERROR_CLASS = 'mt-1 text-xs text-error';

export const ADMIN_BADGE_OK_CLASS =
  'rounded-full bg-success/10 px-2 py-1 text-xs font-medium text-success';

export const ADMIN_BADGE_ERROR_CLASS =
  'rounded-full bg-error/10 px-2 py-1 text-xs font-medium text-error';

export const ADMIN_BADGE_NEUTRAL_CLASS = 'rounded-full bg-bg px-2 py-1 text-xs text-text';

export const ADMIN_SECRET_CLASS =
  'mt-2 block w-full break-all rounded-lg bg-bg px-3 py-2 font-mono text-sm text-text';
