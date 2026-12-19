import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  OnInit,
  signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { form, FormField, maxLength, minLength, required, submit } from '@angular/forms/signals';
import { AdminFacade } from '../../application/facade/admin.facade';
import type { PermissionItem, RoleDetail } from '../../domain/repositories/admin.repository';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AdminNavComponent } from '../components/admin-nav/admin-nav.component';
import { PermissionPickerComponent } from '../components/permission-picker/permission-picker.component';
import {
  ADMIN_ERROR_CLASS,
  ADMIN_FIELD_ERROR_CLASS,
  ADMIN_INPUT_CLASS,
  ADMIN_LABEL_CLASS,
  ADMIN_PAGE_CLASS,
  ADMIN_PRIMARY_BUTTON_CLASS,
  ADMIN_ROLE_FORM_LABELS,
  ADMIN_ROUTES_PATH,
  ADMIN_SECTION_CLASS,
  ADMIN_SUCCESS_CLASS,
  ADMIN_TITLE_CLASS,
  USER_FIELD_LIMITS,
} from '../admin.constants';

/**
 * Criação e edição de papel. O papel de administrador chega aqui somente para leitura: o
 * backend recusa alterá-lo, então a tela desabilita os controles em vez de deixar o
 * administrador montar uma edição que voltaria como erro.
 */
@Component({
  selector: 'app-admin-role-form-page',
  standalone: true,
  imports: [RouterLink, FormField, AdminNavComponent, PermissionPickerComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './admin-role-form.page.html',
})
export class AdminRoleFormPage implements OnInit {
  private readonly adminFacade = inject(AdminFacade);

  protected readonly isLoading = this.adminFacade.isLoading;

  protected readonly labels = ADMIN_ROLE_FORM_LABELS;
  protected readonly routes = ADMIN_ROUTES_PATH;
  protected readonly pageClass = ADMIN_PAGE_CLASS;
  protected readonly titleClass = ADMIN_TITLE_CLASS;
  protected readonly sectionClass = ADMIN_SECTION_CLASS;
  protected readonly labelClass = ADMIN_LABEL_CLASS;
  protected readonly inputClass = ADMIN_INPUT_CLASS;
  protected readonly primaryButtonClass = ADMIN_PRIMARY_BUTTON_CLASS;
  protected readonly errorClass = ADMIN_ERROR_CLASS;
  protected readonly successClass = ADMIN_SUCCESS_CLASS;
  protected readonly fieldErrorClass = ADMIN_FIELD_ERROR_CLASS;

  /** Parâmetro de rota `:id`; indefinido em /admin/roles/new. */
  readonly id = input<string>();

  private readonly roleId = signal<string | null>(null);

  protected readonly detail = signal<RoleDetail | null>(null);
  protected readonly permissions = signal<readonly PermissionItem[]>([]);
  protected readonly selectedCodes = signal<ReadonlySet<string>>(new Set());

  protected readonly loadError = signal<string | null>(null);
  protected readonly formError = signal<string | null>(null);
  protected readonly formMessage = signal<string | null>(null);

  protected readonly isEditMode = computed(() => this.roleId() !== null);
  protected readonly isProtected = computed(() => this.detail()?.isProtected ?? false);
  protected readonly title = computed(() =>
    this.isEditMode() ? this.labels.editTitle : this.labels.createTitle,
  );

  protected readonly model = signal({ name: '' });

  protected readonly roleForm = form(this.model, (p) => {
    required(p.name, { message: ADMIN_ROLE_FORM_LABELS.nameRequired });
    minLength(p.name, USER_FIELD_LIMITS.roleNameMin, { message: ADMIN_ROLE_FORM_LABELS.nameMin });
    maxLength(p.name, USER_FIELD_LIMITS.roleNameMax, { message: ADMIN_ROLE_FORM_LABELS.nameMax });
  });

  ngOnInit(): void {
    this.roleId.set(this.id() ?? null);
    void this.load();
  }

  protected onSubmit(): void {
    submit(this.roleForm, async () => {
      this.formError.set(null);
      this.formMessage.set(null);

      const permissionCodes = [...this.selectedCodes()];
      if (permissionCodes.length === 0) {
        this.formError.set(this.labels.permissionsRequired);
        return;
      }

      try {
        const name = this.model().name;
        const id = this.roleId();

        if (id) {
          await this.adminFacade.updateRole(id, { name, permissionCodes });
          this.formMessage.set(this.labels.updatedMessage);
          await this.loadDetail(id);
        } else {
          const result = await this.adminFacade.createRole({ name, permissionCodes });
          this.roleId.set(result.roleId);
          this.formMessage.set(this.labels.createdMessage);
          await this.loadDetail(result.roleId);
        }
      } catch (error) {
        this.formError.set(extractApiErrorMessage(error));
      }
    });
  }

  private async load(): Promise<void> {
    this.loadError.set(null);
    try {
      this.permissions.set(await this.adminFacade.listPermissions());
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }

    const id = this.roleId();
    if (id) await this.loadDetail(id);
  }

  private async loadDetail(roleId: string): Promise<void> {
    try {
      const detail = await this.adminFacade.getRole(roleId);
      this.detail.set(detail);
      this.model.set({ name: detail.name });
      this.selectedCodes.set(new Set(detail.permissions.map((permission) => permission.code)));
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }
}
