/**
 * Parâmetros do campo de partículas do hero.
 *
 * Os valores replicam a configuração do template de referência (Technoai, `particles.min.js`):
 * partículas ligadas por linhas quando próximas, `grab` no hover (o cursor puxa linhas para as
 * partículas por perto) e `push` no clique (adiciona partículas). O que muda em relação ao
 * original está comentado caso a caso — em geral, para caber em máquina fraca.
 */
export const PARTICLE_FIELD = {
  /**
   * O template usa 150 fixos. Aqui a contagem é proporcional à área do canvas, com teto: num
   * celular 150 partículas custam bateria à toa, e a regra 8 do CLAUDE.md diz que este produto
   * roda em monitor/máquina antiga.
   */
  densityAreaPerParticle: 14000,
  maxCount: 110,
  minCount: 24,

  /** Distância (px) abaixo da qual duas partículas são ligadas por uma linha. */
  linkDistance: 150,
  linkOpacity: 0.4,
  linkWidth: 1,

  /** Raio das partículas, sorteado entre min e max. */
  radiusMin: 1.2,
  radiusMax: 3,
  particleOpacity: 0.55,

  /** Velocidade em px/segundo. O template usa "speed 6" numa escala própria; isto é o equivalente visual. */
  speed: 26,

  /** Hover: puxa linhas do cursor para as partículas dentro deste raio. */
  grabDistance: 140,
  grabOpacity: 0.6,

  /** Clique: quantas partículas nascem no ponto clicado. */
  pushCount: 4,

  /** Acima disto o dispositivo é tratado como "com ponteiro"; abaixo, hover/clique não se aplicam. */
  pointerQuery: '(hover: hover) and (pointer: fine)',

  reducedMotionQuery: '(prefers-reduced-motion: reduce)',

  /** Teto de densidade de pixels: em telas 3x, renderizar em 3x é desperdício para um fundo. */
  maxPixelRatio: 2,
} as const;

/**
 * O canvas não enxerga classe do Tailwind, então lê os tokens de cor direto do CSS custom
 * property — assim o efeito acompanha tema claro, escuro e alto contraste sem duplicar hex
 * (regra 2/6: nenhuma cor literal fora dos tokens).
 *
 * São tokens próprios, e não `--color-primary`: desenhar a constelação no verde do primário a
 * deixava escura sobre a tinta escura do hero. O efeito de referência usa partícula quase branca
 * com linha em teal claro, que é o que estes dois tokens guardam.
 */
export const PARTICLE_FIELD_TOKENS = {
  particle: '--color-particle',
  link: '--color-particle-link',
} as const;

export const PARTICLE_FIELD_LABEL = 'Animação decorativa de fundo';
