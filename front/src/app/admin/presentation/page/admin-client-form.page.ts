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
import type { ClientListItem, PermissionItem } from '../../domain/repositories/admin.repository';
import { extractApiErrorMessage } from '../../../shared/http/api-error';
import { AdminNavComponent } from '../components/admin-nav/admin-nav.component';
import { PermissionPickerComponent } from '../components/permission-picker/permission-picker.component';
import {
  ADMIN_CLIENT_FORM_LABELS,
  ADMIN_ERROR_CLASS,
  ADMIN_FIELD_ERROR_CLASS,
  ADMIN_INPUT_CLASS,
  ADMIN_LABEL_CLASS,
  ADMIN_PAGE_CLASS,
  ADMIN_PRIMARY_BUTTON_CLASS,
  ADMIN_ROUTES_PATH,
  ADMIN_SECRET_CLASS,
  ADMIN_SECTION_CLASS,
  ADMIN_SUCCESS_CLASS,
  ADMIN_TITLE_CLASS,
  USER_FIELD_LIMITS,
} from '../admin.constants';

/**
 * Criação e edição de um client machine-to-machine. Não existe endpoint de detalhe de client:
 * a edição carrega o item da própria listagem, que já traz nome e permissões concedidas.
 */
@Component({
  selector: 'app-admin-client-form-page',
  standalone: true,
  imports: [RouterLink, FormField, AdminNavComponent, PermissionPickerComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './admin-client-form.page.html',
})
export class AdminClientFormPage implements OnInit {
  private readonly adminFacade = inject(AdminFacade);

  protected readonly isLoading = this.adminFacade.isLoading;

  protected readonly labels = ADMIN_CLIENT_FORM_LABELS;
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
  protected readonly secretClass = ADMIN_SECRET_CLASS;

  /** Parâmetro de rota `:id`; indefinido em /admin/clients/new. */
  readonly id = input<string>();

  private readonly clientId = signal<string | null>(null);

  protected readonly permissions = signal<readonly PermissionItem[]>([]);
  protected readonly selectedCodes = signal<ReadonlySet<string>>(new Set());
  protected readonly credentialClientId = signal<string | null>(null);
  protected readonly createdSecret = signal<string | null>(null);

  protected readonly loadError = signal<string | null>(null);
  protected readonly formError = signal<string | null>(null);
  protected readonly formMessage = signal<string | null>(null);

  protected readonly isEditMode = computed(() => this.clientId() !== null);
  protected readonly title = computed(() =>
    this.isEditMode() ? this.labels.editTitle : this.labels.createTitle,
  );

  protected readonly model = signal({ name: '' });

  protected readonly clientForm = form(this.model, (p) => {
    required(p.name, { message: ADMIN_CLIENT_FORM_LABELS.nameRequired });
    minLength(p.name, USER_FIELD_LIMITS.clientNameMin, {
      message: ADMIN_CLIENT_FORM_LABELS.nameMin,
    });
    maxLength(p.name, USER_FIELD_LIMITS.clientNameMax, {
      message: ADMIN_CLIENT_FORM_LABELS.nameMax,
    });
  });

  ngOnInit(): void {
    this.clientId.set(this.id() ?? null);
    void this.load();
  }

  protected onSubmit(): void {
    submit(this.clientForm, async () => {
      this.formError.set(null);
      this.formMessage.set(null);

      const permissionCodes = [...this.selectedCodes()];
      if (permissionCodes.length === 0) {
        this.formError.set(this.labels.permissionsRequired);
        return;
      }

      try {
        const name = this.model().name;
        const id = this.clientId();

        if (id) {
          const result = await this.adminFacade.updateClient(id, { name, permissionCodes });
          this.credentialClientId.set(result.clientId);
          this.formMessage.set(this.labels.updatedMessage);
        } else {
          const result = await this.adminFacade.createClient({ name, permissionCodes });
          this.clientId.set(result.id);
          this.credentialClientId.set(result.clientId);
          this.createdSecret.set(result.clientSecret);
          this.formMessage.set(this.labels.createdMessage);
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

    const id = this.clientId();
    if (!id) return;

    try {
      const clients = await this.adminFacade.listClients();
      const current = clients.find((client: ClientListItem) => client.id === id);
      if (!current) return;

      this.model.set({ name: current.name });
      this.credentialClientId.set(current.clientId);
      this.selectedCodes.set(new Set(current.permissionCodes));
    } catch (error) {
      this.loadError.set(extractApiErrorMessage(error));
    }
  }
}
