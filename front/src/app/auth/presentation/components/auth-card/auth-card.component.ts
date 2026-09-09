import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { LogoComponent } from '../../../../shared/ui/logo/logo.component';
import { ParticleFieldComponent } from '../../../../shared/ui/particle-field/particle-field.component';
import { AUTH_HERO } from './auth-card.constants';

/**
 * Moldura das telas de autenticação: hero escuro da marca com o campo de partículas atrás, a
 * assinatura No Stop TI de um lado e o formulário do outro. Repete a linguagem do hero da home
 * para o login não parecer outro produto, e é a mesma composição do front do CustomerEmployeeAC
 * — os dois são a mesma marca, para o mesmo usuário, que troca entre eles.
 *
 * O wallpaper que ficava aqui saiu: com a assinatura da marca em tamanho grande mais o campo de
 * partículas, uma terceira camada de imagem só competia por atenção, e custava ~800kB no
 * carregamento da tela de login. Na home ele continua, onde uma imagem grande de marca se paga.
 *
 * O cartão do formulário fica numa superfície clara (`bg-bg`) e não sobre a tinta escura de
 * propósito: os campos de entrada usam os tokens `text`/`border`, que acompanham claro/escuro do
 * sistema — sobre a tinta, que é sempre escura, texto e borda desapareceriam no modo claro.
 */
@Component({
  selector: 'app-auth-card',
  standalone: true,
  imports: [LogoComponent, ParticleFieldComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="relative isolate min-h-[calc(100vh-4rem)] overflow-hidden bg-ink">
      <app-particle-field />
      <div class="brand-hero-glow pointer-events-none absolute inset-0"></div>

      <div
        class="relative mx-auto grid max-w-6xl items-center gap-10 px-4 py-12 sm:px-6 lg:grid-cols-2 lg:gap-16 lg:py-20"
      >
        <div class="text-center lg:text-left">
          <app-logo
            variant="lockup"
            tone="ink"
            [height]="hero.logoHeight"
            class="mx-auto block w-full max-w-sm lg:mx-0"
          />

          <h2 class="mt-8 text-3xl font-bold tracking-tight text-ink-text sm:text-4xl">
            {{ hero.headline }}
          </h2>
          <p class="mx-auto mt-4 max-w-md text-base text-ink-muted lg:mx-0">{{ hero.lead }}</p>
        </div>

        <div
          class="w-full max-w-md justify-self-center rounded-2xl border border-border bg-bg p-6 shadow-xl sm:p-8 lg:justify-self-end"
        >
          <h1 class="text-2xl font-semibold text-text">{{ title() }}</h1>
          @if (subtitle()) {
            <p class="mt-2 text-sm text-text-muted">{{ subtitle() }}</p>
          }
          <div class="mt-6">
            <ng-content />
          </div>
          <div class="mt-6 text-center text-sm text-text-muted">
            <ng-content select="[footer]" />
          </div>
        </div>
      </div>
    </section>
  `,
})
export class AuthCardComponent {
  readonly title = input.required<string>();
  readonly subtitle = input<string>('');

  protected readonly hero = AUTH_HERO;
}
