import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LogoComponent } from '../../../shared/ui/logo/logo.component';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [RouterLink, LogoComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <footer class="border-t border-ink-border bg-ink">
      <div class="mx-auto max-w-6xl px-4 py-12 sm:px-6">
        <div class="grid grid-cols-2 gap-8 sm:grid-cols-4">
          <div class="col-span-2 sm:col-span-1">
            <app-logo [height]="22" tone="ink" />
            <p class="mt-3 max-w-xs text-sm text-ink-muted">
              Tecnologia da informação e identidade digital com acesso seguro.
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

          <div>
            <h2 class="text-sm font-semibold text-ink-text">Empresa</h2>
            <ul class="mt-3 space-y-2 text-sm text-ink-muted">
              <li><a routerLink="/" class="transition hover:text-accent">Sobre a No Stop TI</a></li>
            </ul>
          </div>

          <div>
            <h2 class="text-sm font-semibold text-ink-text">Contato</h2>
            <ul class="mt-3 space-y-2 text-sm text-ink-muted">
              <li>
                <a href="tel:+553198859873" class="transition hover:text-accent">(31) 98859-8734</a>
              </li>
              <li>
                <a href="mailto:contato@nostopti.com" class="transition hover:text-accent"
                  >contato&#64;nostopti.com</a
                >
              </li>
              <li>
                <a
                  href="https://www.nostopti.com"
                  target="_blank"
                  rel="noopener"
                  class="transition hover:text-accent"
                  >www.nostopti.com</a
                >
              </li>
            </ul>
          </div>
        </div>

        <div class="mt-10 border-t border-ink-border pt-6 text-sm text-ink-muted">
          &copy; {{ year }} No Stop TI — Tecnologia da Informação. Todos os direitos reservados.
        </div>
      </div>
    </footer>
  `,
})
export class FooterComponent {
  protected readonly year = new Date().getFullYear();
}
