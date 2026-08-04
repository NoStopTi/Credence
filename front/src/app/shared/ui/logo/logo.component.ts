import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-logo',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <span class="inline-flex items-center gap-2" [style.height.px]="size()">
      <svg
        [attr.viewBox]="'0 0 32 32'"
        [attr.width]="size()"
        [attr.height]="size()"
        role="img"
        aria-label="No Stop TI"
      >
        <circle cx="16" cy="16" r="9" class="fill-primary" opacity="0.95" />
        <circle cx="13.5" cy="13" r="3.6" class="fill-primary-hover" opacity="0.55" />
        <g class="stroke-text" stroke-width="0.9" opacity="0.8" fill="none">
          <path
            d="M16 4 L8 9 M16 4 L24 9 M16 4 L16 16
               M8 9 L4 16 M8 9 L16 16 M8 9 L24 9
               M24 9 L28 16 M24 9 L16 16
               M4 16 L16 16 M4 16 L8 23
               M28 16 L16 16 M28 16 L24 23
               M8 23 L16 16 M8 23 L16 28 M8 23 L24 23
               M24 23 L16 16 M24 23 L16 28
               M16 28 L16 16"
          />
        </g>
        <g class="fill-text">
          <circle cx="16" cy="4" r="1.4" />
          <circle cx="8" cy="9" r="1.4" />
          <circle cx="24" cy="9" r="1.4" />
          <circle cx="4" cy="16" r="1.4" />
          <circle cx="28" cy="16" r="1.4" />
          <circle cx="8" cy="23" r="1.4" />
          <circle cx="24" cy="23" r="1.4" />
          <circle cx="16" cy="28" r="1.4" />
          <circle cx="16" cy="16" r="1.4" />
        </g>
      </svg>
      @if (variant() === 'full') {
        <span class="inline-flex items-baseline" [style.font-size.px]="size() * 0.6">
          <span class="font-extrabold tracking-tight text-text">NO STOP</span
          ><span class="font-extrabold tracking-tight text-primary">Ti</span>
        </span>
      }
    </span>
  `,
})
export class LogoComponent {
  readonly variant = input<'mark' | 'full'>('full');
  readonly size = input(28);
}
