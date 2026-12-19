import { DOCUMENT } from '@angular/common';
import { effect, inject, Injectable, signal } from '@angular/core';
import {
  DEFAULT_THEME,
  THEME_ATTRIBUTE,
  THEME_STORAGE_KEY,
  THEMES,
  type ThemeId,
} from './theme.constants';

/**
 * Guarda o tema escolhido e o reflete no atributo `data-theme` do `<html>`, que é o seletor sobre
 * o qual `styles.css` redefine os tokens de cor.
 */
@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly document = inject(DOCUMENT);

  private readonly _theme = signal<ThemeId>(this.readStoredTheme());
  readonly theme = this._theme.asReadonly();

  constructor() {
    effect(() => this.applyTheme(this._theme()));
  }

  setTheme(theme: ThemeId): void {
    this._theme.set(theme);
  }

  toggle(): void {
    this._theme.update((current) =>
      current === THEMES.highContrast ? THEMES.brand : THEMES.highContrast,
    );
  }

  private applyTheme(theme: ThemeId): void {
    this.document.documentElement.setAttribute(THEME_ATTRIBUTE, theme);

    // Um navegador com armazenamento bloqueado (janela anônima, política corporativa) não deve
    // impedir a troca de tema — a escolha simplesmente não sobrevive ao recarregamento.
    try {
      localStorage.setItem(THEME_STORAGE_KEY, theme);
    } catch {
      /* preferência não persistida */
    }
  }

  private readStoredTheme(): ThemeId {
    try {
      const stored = localStorage.getItem(THEME_STORAGE_KEY);

      if (stored === THEMES.brand || stored === THEMES.highContrast) {
        return stored;
      }
    } catch {
      /* sem acesso ao armazenamento: usa o padrão */
    }

    return DEFAULT_THEME;
  }
}
