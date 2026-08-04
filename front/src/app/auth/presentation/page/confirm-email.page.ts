import { ChangeDetectionStrategy, Component, inject, input, resource } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthFacade } from '../../application/facade/auth.facade';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AuthCardComponent } from '../components/auth-card/auth-card.component';

@Component({
  selector: 'app-confirm-email-page',
  standalone: true,
  imports: [RouterLink, AuthCardComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './confirm-email.page.html',
})
export class ConfirmEmailPage {
  private readonly authFacade = inject(AuthFacade);

  /** Vinculado automaticamente ao query param ?token= via withComponentInputBinding(). */
  readonly token = input('');

  protected readonly confirmation = resource({
    params: this.token,
    loader: async ({ params }) => {
      if (!params) {
        throw new Error('Link de confirmação inválido: token ausente.');
      }
      await this.authFacade.confirmEmail(params);
      return true;
    },
  });

  protected errorMessage(): string {
    return extractApiErrorMessage(this.confirmation.error());
  }
}
