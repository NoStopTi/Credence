import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { email, form, FormField, required, submit } from '@angular/forms/signals';
import { AuthFacade } from '../../application/facade/auth.facade';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AuthCardComponent } from '../components/auth-card/auth-card.component';
import { PasswordInputComponent } from '../../../shared/ui/password-input/password-input.component';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [FormField, RouterLink, AuthCardComponent, PasswordInputComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './login.page.html',
})
export class LoginPage {
  private readonly authFacade = inject(AuthFacade);
  private readonly router = inject(Router);

  protected readonly model = signal({ email: '', password: '' });

  protected readonly loginForm = form(this.model, (p) => {
    required(p.email, { message: 'Informe seu e-mail.' });
    email(p.email, { message: 'Informe um e-mail válido.' });
    required(p.password, { message: 'Informe sua senha.' });
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected onSubmit(): void {
    submit(this.loginForm, async () => {
      this.errorMessage.set(null);
      this.isSubmitting.set(true);
      try {
        const current = this.model();
        const result = await this.authFacade.login(current);

        if (result.requiresTwoFactor && result.twoFactorTemporaryToken) {
          await this.router.navigate(['/auth/two-factor-verify'], {
            state: { userId: result.userId, temporaryToken: result.twoFactorTemporaryToken },
          });
          return;
        }

        await this.router.navigate(['/account']);
      } catch (error) {
        this.errorMessage.set(extractApiErrorMessage(error));
      } finally {
        this.isSubmitting.set(false);
      }
    });
  }
}
