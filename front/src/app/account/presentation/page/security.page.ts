import { ChangeDetectionStrategy, Component, inject, resource, signal } from '@angular/core';
import { form, FormField, pattern, required, submit } from '@angular/forms/signals';
import QRCode from 'qrcode';
import { AccountFacade } from '../../application/facade/account.facade';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import type { TwoFactorSetup } from '../../../auth/domain/models/session.model';

const CODE_PATTERN = /^\d{6}$/;

@Component({
  selector: 'app-security-page',
  standalone: true,
  imports: [FormField],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './security.page.html',
})
export class SecurityPage {
  private readonly accountFacade = inject(AccountFacade);

  // --- Ativação ---
  protected readonly setup = signal<TwoFactorSetup | null>(null);
  protected readonly setupError = signal<string | null>(null);
  protected readonly isStartingSetup = signal(false);
  protected readonly activationConfirmed = signal(false);

  protected readonly qrCode = resource({
    params: this.setup,
    loader: ({ params }) => (params ? QRCode.toDataURL(params.qrCodeUri) : Promise.resolve(null)),
  });

  protected readonly confirmModel = signal({ code: '' });
  protected readonly confirmForm = form(this.confirmModel, (p) => {
    required(p.code, { message: 'Informe o código de 6 dígitos.' });
    pattern(p.code, CODE_PATTERN, { message: 'O código deve ter exatamente 6 dígitos.' });
  });
  protected readonly isConfirming = signal(false);

  // --- Desativação ---
  protected readonly disableModel = signal({ code: '' });
  protected readonly disableForm = form(this.disableModel, (p) => {
    required(p.code, { message: 'Informe o código de 6 dígitos.' });
    pattern(p.code, CODE_PATTERN, { message: 'O código deve ter exatamente 6 dígitos.' });
  });
  protected readonly isDisabling = signal(false);
  protected readonly disableError = signal<string | null>(null);
  protected readonly disableSuccess = signal(false);

  protected async startSetup(): Promise<void> {
    this.setupError.set(null);
    this.isStartingSetup.set(true);
    try {
      this.setup.set(await this.accountFacade.setupTwoFactor());
    } catch (error) {
      this.setupError.set(extractApiErrorMessage(error));
    } finally {
      this.isStartingSetup.set(false);
    }
  }

  protected onConfirm(): void {
    const currentSetup = this.setup();
    if (!currentSetup) {
      return;
    }
    submit(this.confirmForm, async () => {
      this.setupError.set(null);
      this.isConfirming.set(true);
      try {
        await this.accountFacade.confirmTwoFactor(currentSetup.secret, this.confirmModel().code);
        this.activationConfirmed.set(true);
      } catch (error) {
        this.setupError.set(extractApiErrorMessage(error));
      } finally {
        this.isConfirming.set(false);
      }
    });
  }

  protected onDisable(): void {
    submit(this.disableForm, async () => {
      this.disableError.set(null);
      this.isDisabling.set(true);
      try {
        await this.accountFacade.disableTwoFactor(this.disableModel().code);
        this.disableSuccess.set(true);
        this.setup.set(null);
        this.activationConfirmed.set(false);
      } catch (error) {
        this.disableError.set(extractApiErrorMessage(error));
      } finally {
        this.isDisabling.set(false);
      }
    });
  }
}
