import { STORAGE_PREFIX } from '../../core/config/app-identity.constants';

/**
 * Temas selecionáveis. Os valores de cor não ficam aqui: vivem como tokens do Design System em
 * `src/theme.css` (`@theme` do Tailwind v4), e este arquivo guarda apenas os identificadores e o
 * texto de UI usados para trocar de tema.
 */
export const THEME_STORAGE_KEY = `${STORAGE_PREFIX}.theme`;

export const THEME_ATTRIBUTE = 'data-theme';

export const THEMES = {
  /** Paleta padrão, acompanhando claro/escuro do sistema. */
  brand: 'brand',
  /**
   * Alto contraste para monitores antigos/limitados (VGA, baixa profundidade de cor): poucas
   * cores, bem separadas entre si, sem tons próximos que "lavam" nessas telas.
   */
  highContrast: 'high-contrast',
} as const;

export type ThemeId = (typeof THEMES)[keyof typeof THEMES];

export const THEME_LABELS: Readonly<Record<ThemeId, string>> = {
  [THEMES.brand]: 'Padrão',
  [THEMES.highContrast]: 'Alto contraste',
};

export const THEME_TOGGLE_LABEL = 'Alternar tema';

/** Mesmo botão, as duas superfícies em que ele aparece: moldura escura e fundo claro. */
export const THEME_TOGGLE_INK_CLASS =
  'flex min-h-11 items-center rounded-xl border border-ink-border px-3 text-sm font-medium ' +
  'text-ink-text transition hover:bg-ink-soft';

export const THEME_TOGGLE_SURFACE_CLASS =
  'flex min-h-11 items-center rounded-xl border border-border px-3 text-sm font-medium ' +
  'text-text transition hover:bg-bg-subtle';

export const DEFAULT_THEME: ThemeId = THEMES.brand;
