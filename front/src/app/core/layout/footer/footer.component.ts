import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { APP_IDENTITY } from '../../config/app-identity.constants';
import { TimezoneService } from '../../services/timezone.service';
import { LogoComponent } from '../../../shared/ui/logo/logo.component';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [RouterLink, LogoComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <footer class="border-t border-ink-border bg-ink">
      <div class="mx-auto max-w-6xl px-4 py-12 sm:px-6">
        <div class="grid grid-cols-1 gap-8 sm:grid-cols-2">
          <div>
            <app-logo [height]="22" tone="ink" />
            <p class="mt-3 max-w-xs text-sm text-ink-muted">
              {{ identity.tagline }}
            </p>
          </div>

          <div>
            <h2 class="text-sm font-semibold text-ink-text">Produto</h2>
            <ul class="mt-3 space-y-2 text-sm text-ink-muted">
              <li><a routerLink="/auth/login" class="transition hover:text-accent">Entrar</a></li>
              <li>
                <a routerLink="/auth/register" class="transition hover:text-accent">Criar conta</a>
              </li>
            </ul>
          </div>
        </div>

        <div class="mt-10 border-t border-ink-border pt-6 text-sm text-ink-muted">
          &copy; {{ year }} {{ identity.name }}. Todos os direitos reservados.
        </div>
      </div>
    </footer>
  `,
})
export class FooterComponent {
  protected readonly identity = APP_IDENTITY;
  protected readonly year = inject(TimezoneService).now().getFullYear();
}
