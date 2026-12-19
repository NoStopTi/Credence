/**
 * Texto de UI e classes do campo de senha com botão mostrar/ocultar.
 * Fonte única: nenhum literal destes deve ser repetido em template ou componente.
 */
export const PASSWORD_INPUT_LABELS = {
  reveal: 'Mostrar senha',
  hide: 'Ocultar senha',
} as const;

/**
 * `pr-12` reserva a faixa do botão para o texto nunca passar por baixo dele.
 * `min-h-11` (44px) atende o alvo de toque mínimo recomendado em telas de toque.
 */
export const PASSWORD_INPUT_FIELD_CLASS =
  'min-h-11 w-full rounded-lg border border-border py-2 pl-3 pr-12 text-text ' +
  'focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/30';

/**
 * Botão sobreposto à direita do input. `min-h-11 min-w-11` garante o mesmo alvo de toque
 * de 44px; `inset-y-0` mantém ele centralizado independentemente da altura do campo.
 */
export const PASSWORD_INPUT_TOGGLE_CLASS =
  'absolute inset-y-0 right-0 flex min-h-11 min-w-11 items-center justify-center rounded-r-lg ' +
  'px-3 text-text-muted transition hover:text-text focus:outline-none focus:ring-2 ' +
  'focus:ring-primary/30 focus:ring-inset';
