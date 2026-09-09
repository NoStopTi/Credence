import { ChangeDetectionStrategy, Component, computed, input, model } from '@angular/core';
import type { PermissionItem } from '../../../domain/repositories/admin.repository';
import {
  ADMIN_LABEL_CLASS,
  ADMIN_ROLE_FORM_LABELS,
  ADMIN_SMALL_BUTTON_CLASS,
} from '../../admin.constants';

interface PermissionGroup {
  readonly name: string;
  readonly items: readonly PermissionItem[];
}

/**
 * Seletor de permissões agrupado pelo prefixo do código (employees, machines, sales...), que o
 * backend já devolve pronto em `group`. O catálogo passa de 45 itens: sem agrupamento e sem os
 * atalhos de marcar/desmarcar grupo, montar um papel vira uma lista plana difícil de conferir.
 *
 * Papéis e clients concedem permissões do mesmo catálogo, então as duas telas usam este mesmo
 * componente em vez de repetirem a grade de checkboxes.
 */
@Component({
  selector: 'app-permission-picker',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-4">
      @for (group of groups(); track group.name) {
        <fieldset class="rounded-xl border border-border p-3">
          <legend class="flex items-center gap-2 px-1">
            <span [class]="labelClass">{{ group.name }}</span>
            @if (!disabled()) {
              <button type="button" [class]="smallButtonClass" (click)="selectGroup(group)">
                {{ labels.selectAll }}
              </button>
              <button type="button" [class]="smallButtonClass" (click)="clearGroup(group)">
                {{ labels.clearAll }}
              </button>
            }
          </legend>

          <div class="mt-2 grid gap-2 sm:grid-cols-2">
            @for (permission of group.items; track permission.code) {
              <label class="flex items-start gap-2 text-sm text-text">
                <input
                  type="checkbox"
                  class="mt-1 h-4 w-4 accent-primary"
                  [disabled]="disabled()"
                  [checked]="isSelected(permission.code)"
                  (change)="toggle(permission.code)"
                />
                <span>
                  {{ permission.description }}
                  <span class="block font-mono text-xs text-text-muted">{{ permission.code }}</span>
                </span>
              </label>
            }
          </div>
        </fieldset>
      }
    </div>

    <p class="mt-2 text-xs text-text-muted">
      {{ selected().size }} {{ labels.selectedSuffix }}
    </p>
  `,
})
export class PermissionPickerComponent {
  readonly permissions = input.required<readonly PermissionItem[]>();
  readonly selected = model.required<ReadonlySet<string>>();
  readonly disabled = input(false);

  protected readonly labels = ADMIN_ROLE_FORM_LABELS;
  protected readonly labelClass = ADMIN_LABEL_CLASS;
  protected readonly smallButtonClass = ADMIN_SMALL_BUTTON_CLASS;

  protected readonly groups = computed<readonly PermissionGroup[]>(() => {
    const byGroup = new Map<string, PermissionItem[]>();

    for (const permission of this.permissions()) {
      const bucket = byGroup.get(permission.group);
      if (bucket) bucket.push(permission);
      else byGroup.set(permission.group, [permission]);
    }

    return [...byGroup.entries()]
      .map(([name, items]) => ({ name, items }))
      .sort((a, b) => a.name.localeCompare(b.name));
  });

  protected isSelected(code: string): boolean {
    return this.selected().has(code);
  }

  protected toggle(code: string): void {
    const next = new Set(this.selected());
    if (next.has(code)) next.delete(code);
    else next.add(code);
    this.selected.set(next);
  }

  protected selectGroup(group: PermissionGroup): void {
    const next = new Set(this.selected());
    for (const permission of group.items) next.add(permission.code);
    this.selected.set(next);
  }

  protected clearGroup(group: PermissionGroup): void {
    const next = new Set(this.selected());
    for (const permission of group.items) next.delete(permission.code);
    this.selected.set(next);
  }
}
