import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { THEMES } from '../../theme/theme.constants';
import { ThemeService } from '../../theme/theme.service';
import { LOGO_ALT, LOGO_ASSETS, LOGO_WORDMARK } from './logo.constants';

/**
 * Assinatura da marca. Substitui o desenho vetorial improvisado que existia aqui antes pelas
 * artes oficiais em `public/branding/`.
 *
 * Duas variantes:
 * - `full` (padrão): globo + "NO STOPTi" em texto. É a do cabeçalho e do rodapé — o texto é
 *   nítido em qualquer tamanho e acompanha o tema.
 * - `lockup`: a assinatura completa como imagem única, incluindo "TECNOLOGIA DA INFORMAÇÃO". É a
 *   do hero de login, onde a marca aparece grande.
 *
 * No tema de alto contraste as artes não são renderizadas: elas são teal claro sobre preto e
 * sumiriam sobre o fundo branco desse tema, então sobra só a versão em texto.
 */
@Component({
  selector: 'app-logo',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (variant() === 'lockup') {
      @if (showArtwork()) {
        <img
          [src]="assets.lockupSource"
          [alt]="alt"
          [width]="lockupWidth()"
          [height]="height()"
          class="block h-auto w-full max-w-full"
          decoding="async"
        />
      } @else {
        <span class="flex flex-col">
          <span class="inline-flex items-baseline" [style.font-size.px]="height() * 0.34">
            <span class="font-extrabold tracking-tight" [class]="leadClass()">{{
              wordmark.lead
            }}</span
            ><span class="font-extrabold tracking-tight" [class]="accentClass()">{{
              wordmark.accent
            }}</span>
          </span>
          <span
            class="font-medium uppercase tracking-[0.2em]"
            [class]="taglineClass()"
            [style.font-size.px]="height() * 0.11"
            >{{ wordmark.tagline }}</span
          >
        </span>
      }
    } @else {
      <span class="inline-flex items-center gap-2">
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
        <span class="inline-flex items-baseline" [style.font-size.px]="height() * 0.62">
          <span class="font-extrabold tracking-tight" [class]="leadClass()">{{
            wordmark.lead
          }}</span
          ><span class="font-extrabold tracking-tight" [class]="accentClass()">{{
            wordmark.accent
          }}</span>
        </span>
      </span>
    }
  `,
})
export class LogoComponent {
  /** `full`: globo + wordmark em texto. `lockup`: a assinatura completa como arte. */
  readonly variant = input<'full' | 'lockup'>('full');
  /** Altura da arte, em px. No `lockup` a largura é derivada dela. */
  readonly height = input(28);
  /** `ink`: sobre a superfície escura da marca. `surface`: sobre fundo claro comum. */
  readonly tone = input<'ink' | 'surface'>('surface');

  protected readonly assets = LOGO_ASSETS;
  protected readonly wordmark = LOGO_WORDMARK;
  protected readonly alt = LOGO_ALT;

  private readonly themeService = inject(ThemeService);

  protected readonly showArtwork = computed(
    () => this.themeService.theme() !== THEMES.highContrast,
  );

  protected readonly markWidth = computed(() =>
    Math.round(this.height() * LOGO_ASSETS.markAspectRatio),
  );

  protected readonly lockupWidth = computed(() =>
    Math.round(this.height() * LOGO_ASSETS.lockupAspectRatio),
  );

  protected readonly leadClass = computed(() =>
    this.tone() === 'ink' ? 'text-ink-text' : 'text-text',
  );

  protected readonly accentClass = computed(() =>
    this.tone() === 'ink' ? 'text-accent' : 'text-primary',
  );

  protected readonly taglineClass = computed(() =>
    this.tone() === 'ink' ? 'text-ink-muted' : 'text-text-muted',
  );
}
