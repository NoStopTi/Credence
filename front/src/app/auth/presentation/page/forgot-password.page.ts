import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { email, form, FormField, required, submit } from '@angular/forms/signals';
import { AuthFacade } from '../../application/facade/auth.facade';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AuthCardComponent } from '../components/auth-card/auth-card.component';

@Component({
  selector: 'app-forgot-password-page',
  standalone: true,
  imports: [FormField, RouterLink, AuthCardComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './forgot-password.page.html',
})
export class ForgotPasswordPage {
  private readonly authFacade = inject(AuthFacade);

  protected readonly model = signal({ email: '' });

  protected readonly requestForm = form(this.model, (p) => {
    required(p.email, { message: 'Informe seu e-mail.' });
    email(p.email, { message: 'Informe um e-mail válido.' });
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly submitted = signal(false);

  protected onSubmit(): void {
    submit(this.requestForm, async () => {
      this.errorMessage.set(null);
      this.isSubmitting.set(true);
      try {
        await this.authFacade.requestPasswordReset(this.model().email);
        this.submitted.set(true);
      } catch (error) {
        this.errorMessage.set(extractApiErrorMessage(error));
      } finally {
        this.isSubmitting.set(false);
      }
    });
  }
}
