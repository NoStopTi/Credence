import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { DateBrPipe } from '../../../shared/pipes/date-br.pipe';
import { DateTimeBrPipe } from '../../../shared/pipes/date-time-br.pipe';
import {
  form,
  FormField,
  maxLength,
  minLength,
  pattern,
  required,
  submit,
  validate,
} from '@angular/forms/signals';
import { AccountFacade } from '../../application/facade/account.facade';
import type { Profile } from '../../domain/repositories/profile.repository';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import {
  ACCOUNT_BADGE_CLASS,
  ACCOUNT_ERROR_CLASS,
  ACCOUNT_FIELD_ERROR_CLASS,
  ACCOUNT_FIELD_LIMITS,
  ACCOUNT_INPUT_CLASS,
  ACCOUNT_LABEL_CLASS,
  ACCOUNT_PAGE_CLASS,
  ACCOUNT_PASSWORD_COMPLEXITY_PATTERN,
  ACCOUNT_PRIMARY_BUTTON_CLASS,
  ACCOUNT_SECTION_CLASS,
  ACCOUNT_SUCCESS_CLASS,
  ACCOUNT_TITLE_CLASS,
  PROFILE_LABELS,
} from '../account.constants';

/**
 * Cadastro do próprio usuário: nome, senha e a leitura dos papéis e permissões efetivas.
 * O e-mail aparece somente para leitura — trocá-lo derruba a sessão e exige nova confirmação,
 * então é uma operação de administrador (ver a tela de edição de usuário em admin/).
 */
@Component({
  selector: 'app-profile-page',
  standalone: true,
  imports: [FormField, DateBrPipe, DateTimeBrPipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './profile.page.html',
})
export class ProfilePage implements OnInit {
  private readonly accountFacade = inject(AccountFacade);
  private readonly router = inject(Router);

  protected readonly isLoading = this.accountFacade.isLoading;

  protected readonly labels = PROFILE_LABELS;
  protected readonly pageClass = ACCOUNT_PAGE_CLASS;
  protected readonly titleClass = ACCOUNT_TITLE_CLASS;
  protected readonly sectionClass = ACCOUNT_SECTION_CLASS;
  protected readonly labelClass = ACCOUNT_LABEL_CLASS;
  protected readonly inputClass = ACCOUNT_INPUT_CLASS;
  protected readonly primaryButtonClass = ACCOUNT_PRIMARY_BUTTON_CLASS;
  protected readonly errorClass = ACCOUNT_ERROR_CLASS;
  protected readonly successClass = ACCOUNT_SUCCESS_CLASS;
  protected readonly fieldErrorClass = ACCOUNT_FIELD_ERROR_CLASS;
  protected readonly badgeClass = ACCOUNT_BADGE_CLASS;

  protected readonly profile = signal<Profile | null>(null);
  protected readonly loadError = signal<string | null>(null);

  // --- Identificação ---
  protected readonly profileModel = signal({ name: '' });
  protected readonly profileForm = form(this.profileModel, (p) => {
    required(p.name, { message: PROFILE_LABELS.nameRequired });
    minLength(p.name, ACCOUNT_FIELD_LIMITS.nameMin, { message: PROFILE_LABELS.nameMin });
    maxLength(p.name, ACCOUNT_FIELD_LIMITS.nameMax, { message: PROFILE_LABELS.nameMax });
  });
  protected readonly profileError = signal<string | null>(null);
  protected readonly profileMessage = signal<string | null>(null);

  // --- Troca de senha ---
  protected readonly passwordModel = signal({
    currentPassword: '',
    newPassword: '',
    confirmPassword: '',
  });
  protected readonly passwordForm = form(this.passwordModel, (p) => {
    required(p.currentPassword, { message: PROFILE_LABELS.currentPasswordRequired });

    required(p.newPassword, { message: PROFILE_LABELS.newPasswordRequired });
    minLength(p.newPassword, ACCOUNT_FIELD_LIMITS.passwordMin, {
      message: PROFILE_LABELS.newPasswordMin,
    });
    maxLength(p.newPassword, ACCOUNT_FIELD_LIMITS.passwordMax, {
      message: PROFILE_LABELS.newPasswordMax,
    });
    pattern(p.newPassword, ACCOUNT_PASSWORD_COMPLEXITY_PATTERN, {
      message: PROFILE_LABELS.newPasswordComplexity,
    });

    required(p.confirmPassword, { message: PROFILE_LABELS.confirmPasswordRequired });
    validate(p.confirmPassword, ({ value, valueOf }) =>
      value() !== valueOf(p.newPassword)
        ? { kind: 'mismatch', message: PROFILE_LABELS.passwordMismatch }
        : undefined,
    );
  });
  protected readonly passwordError = signal<string | null>(null);
  protected readonly passwordMessage = signal<string | null>(null);

  ngOnInit(): void {
    void this.load();
  }

  protected onSaveProfile(): void {
    submit(this.profileForm, async () => {
      this.profileError.set(null);
      this.profileMessage.set(null);
      try {
        await this.accountFacade.updateProfile(this.profileModel().name);
        this.profileMessage.set(this.labels.savedMessage);
        await this.load();
      } catch (error) {
        this.profileError.set(extractApiErrorMessage(error));
      }
    });
  }

  protected onChangePassword(): void {
    submit(this.passwordForm, async () => {
      this.passwordError.set(null);
      this.passwordMessage.set(null);
      try {
        const current = this.passwordModel();
        await this.accountFacade.changePassword(current.currentPassword, current.newPassword);

        // A troca de senha revoga a sessão no servidor, então a única continuação possível
        // é voltar para o login — deixar o usuário nesta tela só produziria erros de 401.
        this.passwordMessage.set(this.labels.passwordChangedMessage);
        await this.router.navigate(['/auth/login']);
      } catch (error) {
        this.passwordError.set(extractApiErrorMessage(error));
      }
    });
  }

  private async load(): Promise<void> {
    this.loadError.set(null);
    try {
      const profile = await this.accountFacade.getProfile();
      this.profile.set(profile);
      this.profileModel.set({ name: profile.name });
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }
}
