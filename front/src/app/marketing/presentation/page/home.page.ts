import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';

type FeatureIcon = 'shield' | 'lock' | 'clock' | 'key' | 'mail' | 'refresh';

interface Feature {
  readonly icon: FeatureIcon;
  readonly title: string;
  readonly description: string;
}

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './home.page.html',
})
export class HomePage {
  protected readonly features: readonly Feature[] = [
    {
      icon: 'shield',
      title: 'Autenticação em duas etapas',
      description:
        'Proteja o acesso com códigos TOTP de aplicativos autenticadores, além de senha.',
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
      description:
        'Tokens de acesso de curta duração com renovação segura via refresh token.',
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
      description: 'Fluxo de redefinição por token com expiração curta, sem expor informação a terceiros.',
    },
  ];
}
