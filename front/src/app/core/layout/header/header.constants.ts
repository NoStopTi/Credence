/** Texto de UI e classes do cabeçalho. Fonte única — nada de literal solto no template. */
export const HEADER_LABELS = {
  home: 'No Stop TI — página inicial',
  openMenu: 'Abrir menu de navegação',
  closeMenu: 'Fechar menu de navegação',
  greeting: 'Olá',
  panel: 'Painel',
  profile: 'Meus dados',
  security: 'Segurança',
  admin: 'Admin',
  logout: 'Sair',
  login: 'Entrar',
  register: 'Criar conta',
} as const;

export const MOBILE_MENU_ID = 'header-mobile-menu';

/**
 * O cabeçalho usa a superfície escura da marca (`ink-*`), não o fundo claro do conteúdo: as artes
 * da logo são teal luminoso sobre preto e só assentam sobre fundo escuro. É também o que separa a
 * moldura do produto da área de conteúdo clara no meio, e o que faz o topo do site continuar o
 * hero da home em vez de cortá-lo com uma faixa branca.
 *
 * Alvo de toque de 44px (`min-h-11`) em todo elemento clicável — abaixo disso o erro de toque em
 * tela pequena cresce muito (DESIGN_SYSTEM.md §5).
 */
export const HEADER_SURFACE_CLASS = 'border-b border-ink-border bg-ink';

export const HEADER_LINK_CLASS =
  'flex min-h-11 items-center rounded-xl px-3 text-sm font-medium text-ink-muted transition ' +
  'hover:bg-ink-soft hover:text-ink-text';

export const HEADER_BUTTON_CLASS =
  'flex min-h-11 items-center rounded-xl border border-ink-border px-4 text-sm font-medium ' +
  'text-ink-text transition hover:bg-ink-soft';

export const HEADER_PRIMARY_BUTTON_CLASS =
  'flex min-h-11 items-center rounded-xl bg-primary px-4 text-sm font-semibold text-white ' +
  'transition hover:bg-primary-hover';

export const HEADER_ICON_BUTTON_CLASS =
  'flex min-h-11 min-w-11 items-center justify-center rounded-xl border border-ink-border ' +
  'text-ink-text transition hover:bg-ink-soft sm:hidden';
