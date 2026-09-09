/** Texto de UI e valores estáticos da home de marketing. Fonte única — nada solto no template. */
export type FeatureIcon = 'shield' | 'lock' | 'clock' | 'key' | 'mail' | 'refresh';

export interface Feature {
  readonly icon: FeatureIcon;
  readonly title: string;
  readonly description: string;
}

/** Altura da assinatura da marca no hero, em px. */
export const HOME_LOGO_HEIGHT = 120;

export const HOME_FEATURES: readonly Feature[] = [
  {
    icon: 'shield',
    title: 'Autenticação em duas etapas',
    description: 'Proteja o acesso com códigos TOTP de aplicativos autenticadores, além de senha.',
  },
  {
    icon: 'lock',
    title: 'Proteção contra invasão',
    description:
      'Bloqueio automático após tentativas de login malsucedidas, com reativação controlada.',
  },
  {
    icon: 'clock',
    title: 'Sessões seguras',
    description: 'Tokens de acesso de curta duração com renovação segura via refresh token.',
  },
  {
    icon: 'key',
    title: 'Política de senha forte',
    description:
      'Exigência de complexidade e expiração periódica para reduzir o risco de comprometimento.',
  },
  {
    icon: 'mail',
    title: 'Confirmação de e-mail',
    description: 'Verificação de identidade no cadastro antes da liberação de acesso.',
  },
  {
    icon: 'refresh',
    title: 'Recuperação de senha',
    description:
      'Fluxo de redefinição por token com expiração curta, sem expor informação a terceiros.',
  },
];
