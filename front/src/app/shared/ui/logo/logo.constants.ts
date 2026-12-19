import { APP_IDENTITY } from '../../../core/config/app-identity.constants';

/**
 * Arte e textos do logo. Fonte única — nem o caminho do arquivo nem o texto aparecem soltos em
 * template. Para trocar o símbolo, substitua o arquivo em `public/branding/` mantendo o nome.
 */
export const LOGO_ASSETS = {
  /** Só o símbolo. A largura é derivada da altura pedida. */
  markSource: 'branding/logo-mark.svg',
  markAspectRatio: 1,
} as const;

/** O nome do sistema sai sempre em texto: nítido em qualquer tamanho e acompanha o tema. */
export const LOGO_WORDMARK = {
  name: APP_IDENTITY.name,
  tagline: APP_IDENTITY.tagline,
} as const;
