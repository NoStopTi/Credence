import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';
import { FormField, type Field } from '@angular/forms/signals';
import {
  PASSWORD_INPUT_FIELD_CLASS,
  PASSWORD_INPUT_LABELS,
  PASSWORD_INPUT_TOGGLE_CLASS,
} from './password-input.constants';

/**
 * Campo de senha com botão de mostrar/ocultar o conteúdo.
 *
 * O botão é `type="button"` de propósito: dentro de um `<form>`, o default seria `submit` e
 * revelar a senha enviaria o formulário. `aria-pressed` comunica o estado a leitores de tela, e o
 * `aria-label` muda junto com a ação, para quem navega sem enxergar o ícone saber o que vai
 * acontecer. O campo nunca sai do DOM ao alternar — só o `type` muda — então o valor digitado e a
 * posição do cursor são preservados.
 *
 * O `<label>` fica fora do componente, na página, apontando para `inputId` via `for`.
 */
@Component({
  selector: 'app-password-input',
  standalone: true,
  imports: [FormField],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="relative">
      <input
        [id]="inputId()"
        [type]="isRevealed() ? 'text' : 'password'"
        [attr.autocomplete]="autocomplete()"
        [attr.placeholder]="placeholder()"
        [attr.aria-describedby]="describedBy()"
        [formField]="field()"
        [class]="fieldClass"
      />
      <button
        type="button"
        (click)="toggle()"
        [attr.aria-label]="toggleLabel()"
        [attr.aria-pressed]="isRevealed()"
        [title]="toggleLabel()"
        [class]="toggleClass"
      >
        @if (isRevealed()) {
          <!-- olho cortado = "ocultar" -->
          <svg
            aria-hidden="true"
            xmlns="http://www.w3.org/2000/svg"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            stroke-width="2"
            stroke-linecap="round"
            stroke-linejoin="round"
            class="h-5 w-5"
          >
            <path d="M9.88 9.88a3 3 0 1 0 4.24 4.24" />
            <path
              d="M10.73 5.08A10.43 10.43 0 0 1 12 5c7 0 10 7 10 7a13.16 13.16 0 0 1-1.67 2.68"
            />
            <path d="M6.61 6.61A13.526 13.526 0 0 0 2 12s3 7 10 7a9.74 9.74 0 0 0 5.39-1.61" />
            <line x1="2" y1="2" x2="22" y2="22" />
          </svg>
        } @else {
          <!-- olho aberto = "mostrar" -->
          <svg
            aria-hidden="true"
            xmlns="http://www.w3.org/2000/svg"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            stroke-width="2"
            stroke-linecap="round"
            stroke-linejoin="round"
            class="h-5 w-5"
          >
            <path d="M2 12s3-7 10-7 10 7 10 7-3 7-10 7-10-7-10-7Z" />
            <circle cx="12" cy="12" r="3" />
          </svg>
        }
      </button>
    </div>
  `,
})
export class PasswordInputComponent {
  /** Campo de Signal Forms que guarda o valor da senha. */
  readonly field = input.required<Field<string>>();

  /** Usado no `for` do `<label>` que fica na página. */
  readonly inputId = input.required<string>();

  readonly autocomplete = input<string>('current-password');
  readonly placeholder = input<string | null>(null);
  readonly describedBy = input<string | null>(null);

  protected readonly isRevealed = signal(false);

  protected readonly fieldClass = PASSWORD_INPUT_FIELD_CLASS;
  protected readonly toggleClass = PASSWORD_INPUT_TOGGLE_CLASS;

  protected readonly toggleLabel = computed(() =>
    this.isRevealed() ? PASSWORD_INPUT_LABELS.hide : PASSWORD_INPUT_LABELS.reveal,
  );

  protected toggle(): void {
    this.isRevealed.update((revealed) => !revealed);
  }
}
