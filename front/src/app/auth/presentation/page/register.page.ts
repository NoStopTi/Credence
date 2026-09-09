import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  email,
  form,
  FormField,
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
  selector: 'app-register-page',
  standalone: true,
  imports: [FormField, RouterLink, AuthCardComponent, PasswordInputComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './register.page.html',
})
export class RegisterPage {
  private readonly authFacade = inject(AuthFacade);

  protected readonly model = signal({ name: '', email: '', password: '', confirmPassword: '' });

  protected readonly registerForm = form(this.model, (p) => {
    required(p.name, { message: 'Informe seu nome.' });
    minLength(p.name, 2, { message: 'O nome deve ter ao menos 2 caracteres.' });
    maxLength(p.name, 100, { message: 'O nome deve ter no máximo 100 caracteres.' });

    required(p.email, { message: 'Informe seu e-mail.' });
    email(p.email, { message: 'Informe um e-mail válido.' });

    required(p.password, { message: 'Informe uma senha.' });
    minLength(p.password, 8, { message: 'A senha deve ter ao menos 8 caracteres.' });
    maxLength(p.password, 128, { message: 'A senha deve ter no máximo 128 caracteres.' });
    pattern(p.password, PASSWORD_COMPLEXITY, {
      message: 'A senha deve conter maiúscula, minúscula, número e caractere especial.',
    });

    required(p.confirmPassword, { message: 'Confirme sua senha.' });
    validate(p.confirmPassword, ({ value, valueOf }) =>
      value() !== valueOf(p.password)
        ? { kind: 'mismatch', message: 'As senhas não coincidem.' }
        : undefined,
    );
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly registered = signal(false);

  protected onSubmit(): void {
    submit(this.registerForm, async () => {
      this.errorMessage.set(null);
      this.isSubmitting.set(true);
      try {
        const current = this.model();
        await this.authFacade.register({
          name: current.name,
          email: current.email,
          password: current.password,
        });
        this.registered.set(true);
      } catch (error) {
        this.errorMessage.set(extractApiErrorMessage(error));
      } finally {
        this.isSubmitting.set(false);
      }
    });
  }
}
