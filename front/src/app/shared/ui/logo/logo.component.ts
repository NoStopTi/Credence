import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { THEMES } from '../../theme/theme.constants';
import { ThemeService } from '../../theme/theme.service';
import { LOGO_ASSETS, LOGO_WORDMARK } from './logo.constants';

/**
 * Logo do sistema, em duas variantes:
 * - `full` (padrão): símbolo + nome em texto. É a do cabeçalho e do rodapé.
 * - `lockup`: símbolo, nome e frase de apoio, em tamanho grande. É a das telas de autenticação.
 *
 * No tema de alto contraste o símbolo não é renderizado: sobra só o texto.
 */
@Component({
  selector: 'app-logo',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (variant() === 'lockup') {
      <span class="inline-flex flex-col items-center gap-3 lg:items-start">
        @if (showArtwork()) {
          <img
            [src]="assets.markSource"
            alt=""
            [width]="lockupMarkWidth()"
            [height]="lockupMarkHeight()"
            class="block shrink-0"
            [style.height.px]="lockupMarkHeight()"
            [style.width.px]="lockupMarkWidth()"
            decoding="async"
          />
        }
        <span class="flex flex-col">
          <span
            class="font-extrabold tracking-tight"
            [class]="nameClass()"
            [style.font-size.px]="height() * 0.34"
            >{{ wordmark.name }}</span
          >
          <span
            class="font-medium uppercase tracking-[0.2em]"
            [class]="taglineClass()"
            [style.font-size.px]="height() * 0.11"
            >{{ wordmark.tagline }}</span
          >
        </span>
      </span>
    } @else {
      <span class="flex min-w-0 items-center gap-2">
        @if (showArtwork()) {
          <img
            [src]="assets.markSource"
            alt=""
            [width]="markWidth()"
            [height]="height()"
            class="block shrink-0"
            [style.height.px]="height()"
            [style.width.px]="markWidth()"
            decoding="async"
          />
        }
        <span
          class="truncate font-extrabold tracking-tight"
          [class]="nameClass()"
          [style.font-size.px]="height() * 0.62"
          >{{ wordmark.name }}</span
        >
      </span>
    }
  `,
})
export class LogoComponent {
  /** `full`: símbolo + nome. `lockup`: símbolo + nome + frase de apoio. */
  readonly variant = input<'full' | 'lockup'>('full');
  /** Altura de referência, em px: o tamanho do texto é derivado dela. */
  readonly height = input(28);
  /** `ink`: sobre a superfície escura. `surface`: sobre fundo claro comum. */
  readonly tone = input<'ink' | 'surface'>('surface');

  protected readonly assets = LOGO_ASSETS;
  protected readonly wordmark = LOGO_WORDMARK;

  private readonly themeService = inject(ThemeService);

  protected readonly showArtwork = computed(
    () => this.themeService.theme() !== THEMES.highContrast,
  );

  protected readonly markWidth = computed(() =>
    Math.round(this.height() * LOGO_ASSETS.markAspectRatio),
  );

  protected readonly lockupMarkHeight = computed(() => Math.round(this.height() * 0.5));

  protected readonly lockupMarkWidth = computed(() =>
    Math.round(this.lockupMarkHeight() * LOGO_ASSETS.markAspectRatio),
  );

  protected readonly nameClass = computed(() =>
    this.tone() === 'ink' ? 'text-ink-text' : 'text-text',
  );

  protected readonly taglineClass = computed(() =>
    this.tone() === 'ink' ? 'text-ink-muted' : 'text-text-muted',
  );
}
