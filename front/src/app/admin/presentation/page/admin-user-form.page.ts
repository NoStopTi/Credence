import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  OnInit,
  signal,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { DateTimeBrPipe } from '../../../shared/pipes/date-time-br.pipe';
import {
  email,
  form,
  FormField,
  maxLength,
  minLength,
  required,
  submit,
} from '@angular/forms/signals';
import { AdminFacade } from '../../application/facade/admin.facade';
import type { RoleListItem, UserDetail } from '../../domain/repositories/admin.repository';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AdminNavComponent } from '../components/admin-nav/admin-nav.component';
import {
  ADMIN_DANGER_BUTTON_CLASS,
  ADMIN_ERROR_CLASS,
  ADMIN_FIELD_ERROR_CLASS,
  ADMIN_INPUT_CLASS,
  ADMIN_LABEL_CLASS,
  ADMIN_PAGE_CLASS,
  ADMIN_PRIMARY_BUTTON_CLASS,
  ADMIN_ROUTES_PATH,
  ADMIN_SECONDARY_BUTTON_CLASS,
  ADMIN_SECRET_CLASS,
  ADMIN_SECTION_CLASS,
  ADMIN_SUCCESS_CLASS,
  ADMIN_TITLE_CLASS,
  ADMIN_USER_FORM_LABELS,
  PASSWORD_COMPLEXITY_PATTERN,
  USER_FIELD_LIMITS,
  USER_STATUS_LABELS,
} from '../admin.constants';

/**
 * Criação e edição de usuário na mesma tela. Em modo de edição ela também concentra as ações
 * administrativas da conta (senha, e-mail, sessões, 2FA, exclusão), porque todas partem da
 * mesma pergunta — "o que fazer com este usuário?" — e separá-las em telas obrigaria o
 * administrador a navegar de volta à listagem entre uma ação e a seguinte.
 */
@Component({
  selector: 'app-admin-user-form-page',
  standalone: true,
  imports: [RouterLink, FormField, DateTimeBrPipe, AdminNavComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './admin-user-form.page.html',
})
export class AdminUserFormPage implements OnInit {
  private readonly adminFacade = inject(AdminFacade);
  private readonly router = inject(Router);

  protected readonly isLoading = this.adminFacade.isLoading;

  protected readonly labels = ADMIN_USER_FORM_LABELS;
  protected readonly statusLabels = USER_STATUS_LABELS;
  protected readonly routes = ADMIN_ROUTES_PATH;
  protected readonly pageClass = ADMIN_PAGE_CLASS;
  protected readonly titleClass = ADMIN_TITLE_CLASS;
  protected readonly sectionClass = ADMIN_SECTION_CLASS;
  protected readonly labelClass = ADMIN_LABEL_CLASS;
  protected readonly inputClass = ADMIN_INPUT_CLASS;
  protected readonly primaryButtonClass = ADMIN_PRIMARY_BUTTON_CLASS;
  protected readonly secondaryButtonClass = ADMIN_SECONDARY_BUTTON_CLASS;
  protected readonly dangerButtonClass = ADMIN_DANGER_BUTTON_CLASS;
  protected readonly errorClass = ADMIN_ERROR_CLASS;
  protected readonly successClass = ADMIN_SUCCESS_CLASS;
  protected readonly fieldErrorClass = ADMIN_FIELD_ERROR_CLASS;
  protected readonly secretClass = ADMIN_SECRET_CLASS;

  /**
   * Vem do parâmetro de rota `:id` via withComponentInputBinding (ver app.config.ts).
   * Indefinido na rota de criação, /admin/users/new.
   */
  readonly id = input<string>();

  /**
   * Espelha `id`, mas é gravável: depois de criar o usuário a tela passa a operar em modo de
   * edição sobre o registro recém-criado, sem navegar de novo.
   */
  private readonly userId = signal<string | null>(null);

  protected readonly detail = signal<UserDetail | null>(null);
  protected readonly roles = signal<readonly RoleListItem[]>([]);
  protected readonly selectedRoleIds = signal<ReadonlySet<string>>(new Set());
  protected readonly generatedPassword = signal<string | null>(null);

  protected readonly loadError = signal<string | null>(null);
  protected readonly formError = signal<string | null>(null);
  protected readonly formMessage = signal<string | null>(null);
  protected readonly actionError = signal<string | null>(null);
  protected readonly actionMessage = signal<string | null>(null);

  protected readonly isEditMode = computed(() => this.userId() !== null);
  protected readonly title = computed(() =>
    this.isEditMode() ? this.labels.editTitle : this.labels.createTitle,
  );

  protected readonly model = signal({ name: '', email: '', password: '', confirmEmail: false });

  protected readonly userForm = form(this.model, (p) => {
    required(p.name, { message: ADMIN_USER_FORM_LABELS.nameRequired });
    minLength(p.name, USER_FIELD_LIMITS.nameMin, { message: ADMIN_USER_FORM_LABELS.nameMin });
    maxLength(p.name, USER_FIELD_LIMITS.nameMax, { message: ADMIN_USER_FORM_LABELS.nameMax });

    required(p.email, { message: ADMIN_USER_FORM_LABELS.emailRequired });
    email(p.email, { message: ADMIN_USER_FORM_LABELS.emailInvalid });
    maxLength(p.email, USER_FIELD_LIMITS.emailMax, { message: ADMIN_USER_FORM_LABELS.emailMax });
  });

  // A senha fica fora do formulário validado porque é opcional em ambos os modos: em branco
  // significa "gere uma senha temporária" na criação e "não mexer na senha" na edição.
  protected readonly passwordDraft = signal('');
  protected readonly requireChangeOnNextLogin = signal(true);
  protected readonly isDeleteConfirmVisible = signal(false);

  ngOnInit(): void {
    this.userId.set(this.id() ?? null);
    void this.load();
  }

  /**
   * A senha é opcional nos dois modos, então fica fora do formulário validado — mas quando o
   * administrador digita uma, ela precisa passar pelas mesmas regras que o backend cobra.
   */
  protected passwordDraftError(): string | null {
    const password = this.passwordDraft().trim();
    if (!password) return null;

    if (password.length < USER_FIELD_LIMITS.passwordMin) return this.labels.passwordMin;
    if (password.length > USER_FIELD_LIMITS.passwordMax) return this.labels.passwordMax;
    if (!PASSWORD_COMPLEXITY_PATTERN.test(password)) return this.labels.passwordComplexity;

    return null;
  }

  protected isRoleSelected(roleId: string): boolean {
    return this.selectedRoleIds().has(roleId);
  }

  protected toggleRole(roleId: string): void {
    const next = new Set(this.selectedRoleIds());
    if (next.has(roleId)) next.delete(roleId);
    else next.add(roleId);
    this.selectedRoleIds.set(next);
  }

  protected onPasswordInput(event: Event): void {
    this.passwordDraft.set((event.target as HTMLInputElement).value);
  }

  protected onConfirmEmailToggle(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.model.update((current) => ({ ...current, confirmEmail: checked }));
  }

  protected onRequireChangeToggle(event: Event): void {
    this.requireChangeOnNextLogin.set((event.target as HTMLInputElement).checked);
  }

  protected onSubmit(): void {
    submit(this.userForm, async () => {
      this.formError.set(null);
      this.formMessage.set(null);

      const passwordError = this.passwordDraftError();
      if (passwordError) {
        this.formError.set(passwordError);
        return;
      }

      try {
        if (this.isEditMode()) await this.saveExistingUser();
        else await this.createUser();
      } catch (error) {
        this.formError.set(extractApiErrorMessage(error));
      }
    });
  }

  protected async saveRoles(): Promise<void> {
    const id = this.userId();
    if (!id) return;

    this.actionError.set(null);
    this.actionMessage.set(null);
    try {
      await this.adminFacade.setUserRoles(id, [...this.selectedRoleIds()]);
      this.actionMessage.set(this.labels.rolesSavedMessage);
      await this.loadDetail(id);
    } catch (error) {
      this.actionError.set(extractApiErrorMessage(error));
    }
  }

  protected async resetPassword(): Promise<void> {
    const id = this.userId();
    if (!id) return;

    const passwordError = this.passwordDraftError();
    if (passwordError) {
      this.actionError.set(passwordError);
      return;
    }

    await this.runAction(async () => {
      const result = await this.adminFacade.resetUserPassword(id, {
        newPassword: this.passwordDraft().trim() || null,
        requireChangeOnNextLogin: this.requireChangeOnNextLogin(),
      });
      this.generatedPassword.set(result.generatedPassword);
      this.passwordDraft.set('');
      return this.labels.passwordResetMessage;
    });
  }

  protected async resendConfirmation(): Promise<void> {
    const id = this.userId();
    if (!id) return;

    await this.runAction(async () => {
      await this.adminFacade.resendEmailConfirmation(id);
      return this.labels.resendConfirmationMessage;
    });
  }

  protected async confirmEmailNow(): Promise<void> {
    const id = this.userId();
    if (!id) return;

    await this.runAction(async () => {
      await this.adminFacade.confirmUserEmail(id);
      return this.labels.emailConfirmedMessage;
    });
  }

  protected async revokeSessions(): Promise<void> {
    const id = this.userId();
    if (!id) return;

    await this.runAction(async () => {
      await this.adminFacade.revokeUserSessions(id);
      return this.labels.sessionsRevokedMessage;
    });
  }

  protected async disableTwoFactor(): Promise<void> {
    const id = this.userId();
    if (!id) return;

    await this.runAction(async () => {
      await this.adminFacade.disableUserTwoFactor(id);
      return this.labels.twoFactorDisabledMessage;
    });
  }

  /**
   * Exclusão em dois passos, com a confirmação dentro da própria tela: um confirm() nativo do
   * navegador não é estilizável, não respeita o tema e é anunciado fora do contexto da página.
   */
  protected requestDelete(): void {
    this.actionError.set(null);
    this.isDeleteConfirmVisible.set(true);
  }

  protected cancelDelete(): void {
    this.isDeleteConfirmVisible.set(false);
  }

  protected async deleteUser(): Promise<void> {
    const id = this.userId();
    if (!id) return;

    this.actionError.set(null);
    try {
      await this.adminFacade.deleteUser(id);
      await this.router.navigateByUrl(this.routes.users);
    } catch (error) {
      this.isDeleteConfirmVisible.set(false);
      this.actionError.set(extractApiErrorMessage(error));
    }
  }

  private async createUser(): Promise<void> {
    const current = this.model();
    const result = await this.adminFacade.createUser({
      name: current.name,
      email: current.email,
      password: this.passwordDraft().trim() || null,
      confirmEmail: current.confirmEmail,
      roleIds: [...this.selectedRoleIds()],
    });

    this.generatedPassword.set(result.generatedPassword);
    this.passwordDraft.set('');
    this.userId.set(result.userId);
    this.formMessage.set(this.labels.createdMessage);
    await this.loadDetail(result.userId);
  }

  private async saveExistingUser(): Promise<void> {
    const id = this.userId();
    if (!id) return;

    const current = this.model();
    const result = await this.adminFacade.updateUser(id, {
      name: current.name,
      email: current.email,
    });

    this.formMessage.set(
      result.emailChanged ? this.labels.emailChangedMessage : this.labels.updatedMessage,
    );
    await this.loadDetail(id);
  }

  /** Ações administrativas compartilham o mesmo tratamento de mensagem e de erro. */
  private async runAction(action: () => Promise<string>): Promise<void> {
    const id = this.userId();
    if (!id) return;

    this.actionError.set(null);
    this.actionMessage.set(null);
    try {
      this.actionMessage.set(await action());
      await this.loadDetail(id);
    } catch (error) {
      this.actionError.set(extractApiErrorMessage(error));
    }
  }

  private async load(): Promise<void> {
    this.loadError.set(null);
    try {
      this.roles.set(await this.adminFacade.listRoles());
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }

    const id = this.userId();
    if (id) await this.loadDetail(id);
  }

  private async loadDetail(userId: string): Promise<void> {
    try {
      const detail = await this.adminFacade.getUser(userId);
      this.detail.set(detail);
      this.model.set({
        name: detail.name,
        email: detail.email,
        password: '',
        confirmEmail: detail.isEmailConfirmed,
      });
      this.selectedRoleIds.set(new Set(detail.roles.map((role) => role.id)));
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }
}
