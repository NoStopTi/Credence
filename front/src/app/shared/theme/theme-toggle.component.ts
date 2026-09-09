import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import {
  THEME_LABELS,
  THEME_TOGGLE_INK_CLASS,
  THEME_TOGGLE_LABEL,
  THEME_TOGGLE_SURFACE_CLASS,
  THEMES,
} from './theme.constants';
import { ThemeService } from './theme.service';

/**
 * Alterna entre o tema da marca e o de alto contraste. Fica no cabeçalho, disponível em qualquer
 * tela, porque quem precisa do alto contraste precisa dele desde a primeira tela — não depois de
 * navegar até uma página de configurações.
 *
 * `tone` existe porque o botão vive tanto sobre a moldura escura da marca (cabeçalho) quanto
 * sobre fundo claro: são os mesmos tokens semânticos, famílias diferentes.
 */
@Component({
  selector: 'app-theme-toggle',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <button
      type="button"
      (click)="themeService.toggle()"
      [attr.aria-label]="ariaLabel()"
      [attr.aria-pressed]="isHighContrast()"
      [title]="ariaLabel()"
      [class]="buttonClass()"
    >
      {{ currentLabel() }}
    </button>
  `,
})
export class ThemeToggleComponent {
  readonly tone = input<'ink' | 'surface'>('surface');

  protected readonly themeService = inject(ThemeService);

  protected readonly isHighContrast = computed(
    () => this.themeService.theme() === THEMES.highContrast,
  );

  protected readonly currentLabel = computed(() => THEME_LABELS[this.themeService.theme()]);

  protected readonly ariaLabel = computed(
    () => `${THEME_TOGGLE_LABEL} (atual: ${this.currentLabel()})`,
  );

  protected readonly buttonClass = computed(() =>
    this.tone() === 'ink' ? THEME_TOGGLE_INK_CLASS : THEME_TOGGLE_SURFACE_CLASS,
  );
}
