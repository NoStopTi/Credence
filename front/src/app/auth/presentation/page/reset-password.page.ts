import { ChangeDetectionStrategy, Component, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import {
  form,
  maxLength,
  minLength,
  pattern,
  required,
  submit,
  validate,
} from '@angular/forms/signals';
import { AuthFacade } from '../../application/facade/auth.facade';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AuthCardComponent } from '../components/auth-card/auth-card.component';
import { PasswordInputComponent } from '../../../shared/ui/password-input/password-input.component';

const PASSWORD_COMPLEXITY = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$/;

@Component({
  selector: 'app-reset-password-page',
  standalone: true,
  imports: [RouterLink, AuthCardComponent, PasswordInputComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './reset-password.page.html',
})
export class ResetPasswordPage {
  private readonly authFacade = inject(AuthFacade);
  private readonly router = inject(Router);

  /** Vinculado automaticamente ao query param ?token= via withComponentInputBinding(). */
  readonly token = input('');

  protected readonly model = signal({ newPassword: '', confirmPassword: '' });

  protected readonly resetForm = form(this.model, (p) => {
    required(p.newPassword, { message: 'Informe a nova senha.' });
    minLength(p.newPassword, 8, { message: 'A senha deve ter ao menos 8 caracteres.' });
    maxLength(p.newPassword, 128, { message: 'A senha deve ter no máximo 128 caracteres.' });
    pattern(p.newPassword, PASSWORD_COMPLEXITY, {
      message: 'A senha deve conter maiúscula, minúscula, número e caractere especial.',
    });

    required(p.confirmPassword, { message: 'Confirme a nova senha.' });
    validate(p.confirmPassword, ({ value, valueOf }) =>
      value() !== valueOf(p.newPassword)
        ? { kind: 'mismatch', message: 'As senhas não coincidem.' }
        : undefined,
    );
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected onSubmit(): void {
    submit(this.resetForm, async () => {
      this.errorMessage.set(null);
      this.isSubmitting.set(true);
      try {
        await this.authFacade.resetPassword(this.token(), this.model().newPassword);
        await this.router.navigate(['/auth/login']);
      } catch (error) {
        this.errorMessage.set(extractApiErrorMessage(error));
      } finally {
        this.isSubmitting.set(false);
      }
    });
  }
}
