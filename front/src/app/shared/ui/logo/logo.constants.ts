/**
 * Artes e textos da marca No Stop TI. Fonte única — nem o caminho do arquivo nem o texto da
 * assinatura aparecem soltos em template.
 *
 * As duas artes vivem em `public/branding/` e foram recortadas das artes oficiais da marca com o
 * preto do fundo removido (canal alpha), então compõem sobre qualquer superfície escura. Elas são
 * teal luminoso: só funcionam sobre a família de tokens `ink-*`, nunca sobre fundo claro.
 */
export const LOGO_ASSETS = {
  /** Só o globo. Proporção 206x180 — a largura é derivada da altura pedida. */
  markSource: 'branding/logo-mark.png',
  markAspectRatio: 206 / 180,

  /** Assinatura completa: globo + "NO STOPTi" + "TECNOLOGIA DA INFORMAÇÃO". Proporção 770x280. */
  lockupSource: 'branding/logo-lockup.png',
  lockupAspectRatio: 770 / 280,
} as const;

/**
 * Versão em texto da assinatura. Não é só acessibilidade: é o que aparece no tema de alto
 * contraste, onde a arte da marca (linhas finas claras sobre preto) seria ilegível.
 */
export const LOGO_WORDMARK = {
  lead: 'NO STOP',
  accent: 'Ti',
  tagline: 'Tecnologia da Informação',
} as const;

export const LOGO_ALT = 'No Stop TI — Tecnologia da Informação';
