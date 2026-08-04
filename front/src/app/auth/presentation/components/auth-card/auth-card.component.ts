import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-auth-card',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="flex min-h-[calc(100vh-4rem)] items-center justify-center bg-bg-subtle px-4 py-12">
      <div class="w-full max-w-md rounded-2xl border border-border bg-bg p-8 shadow-sm">
        <h1 class="text-2xl font-semibold text-text">{{ title() }}</h1>
        @if (subtitle()) {
          <p class="mt-2 text-sm text-text-muted">{{ subtitle() }}</p>
        }
        <div class="mt-6">
          <ng-content />
        </div>
        <div class="mt-6 text-center text-sm text-text-muted">
          <ng-content select="[footer]" />
        </div>
      </div>
    </div>
  `,
})
export class AuthCardComponent {
  readonly title = input.required<string>();
  readonly subtitle = input<string>('');
}
