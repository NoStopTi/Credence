import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { form, FormField, pattern, required, submit } from '@angular/forms/signals';
import { AuthFacade } from '../../application/facade/auth.facade';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AuthCardComponent } from '../components/auth-card/auth-card.component';

interface TwoFactorNavigationState {
  readonly userId: string;
  readonly temporaryToken: string;
}

@Component({
  selector: 'app-two-factor-verify-page',
  standalone: true,
  imports: [FormField, RouterLink, AuthCardComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './two-factor-verify.page.html',
})
export class TwoFactorVerifyPage {
  private readonly authFacade = inject(AuthFacade);
  private readonly router = inject(Router);

  /** Só chega aqui vindo do login com 2FA pendente (ver login.page.ts). */
  private readonly navigationState = history.state as Partial<TwoFactorNavigationState>;

  protected readonly missingSession =
    !this.navigationState?.userId || !this.navigationState?.temporaryToken;

  protected readonly model = signal({ code: '' });

  protected readonly verifyForm = form(this.model, (p) => {
    required(p.code, { message: 'Informe o código de 6 dígitos.' });
    pattern(p.code, /^\d{6}$/, { message: 'O código deve ter exatamente 6 dígitos.' });
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected onSubmit(): void {
    if (this.missingSession) {
      return;
    }
    submit(this.verifyForm, async () => {
      this.errorMessage.set(null);
      this.isSubmitting.set(true);
      try {
        await this.authFacade.verifyTwoFactor({
          userId: this.navigationState.userId!,
          temporaryToken: this.navigationState.temporaryToken!,
          code: this.model().code,
        });
        await this.router.navigate(['/account']);
      } catch (error) {
        this.errorMessage.set(extractApiErrorMessage(error));
      } finally {
        this.isSubmitting.set(false);
      }
    });
  }
}
