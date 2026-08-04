import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LogoComponent } from '../../../shared/ui/logo/logo.component';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [RouterLink, LogoComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <footer class="border-t border-border bg-bg-subtle">
      <div class="mx-auto max-w-6xl px-4 py-12 sm:px-6">
        <div class="grid grid-cols-2 gap-8 sm:grid-cols-4">
          <div class="col-span-2 sm:col-span-1">
            <app-logo [size]="22" />
            <p class="mt-3 max-w-xs text-sm text-text-muted">
              Tecnologia da informação e identidade digital com acesso seguro.
            </p>
          </div>

          <div>
            <h2 class="text-sm font-semibold text-text">Produto</h2>
            <ul class="mt-3 space-y-2 text-sm text-text-muted">
              <li><a routerLink="/auth/login" class="hover:text-text">Entrar</a></li>
              <li><a routerLink="/auth/register" class="hover:text-text">Criar conta</a></li>
            </ul>
          </div>

          <div>
            <h2 class="text-sm font-semibold text-text">Empresa</h2>
            <ul class="mt-3 space-y-2 text-sm text-text-muted">
              <li><a routerLink="/" class="hover:text-text">Sobre a No Stop TI</a></li>
            </ul>
          </div>

          <div>
            <h2 class="text-sm font-semibold text-text">Contato</h2>
            <ul class="mt-3 space-y-2 text-sm text-text-muted">
              <li><a href="tel:+553198859873" class="hover:text-text">(31) 98859-8734</a></li>
              <li>
                <a href="mailto:contato@nostopti.com" class="hover:text-text">contato&#64;nostopti.com</a>
              </li>
              <li>
                <a href="https://www.nostopti.com" target="_blank" rel="noopener" class="hover:text-text"
                  >www.nostopti.com</a
                >
              </li>
            </ul>
          </div>
        </div>

        <div
          class="mt-10 border-t border-border pt-6 text-sm text-text-muted"
        >
          &copy; {{ year }} No Stop TI — Tecnologia da Informação. Todos os direitos reservados.
        </div>
      </div>
    </footer>
  `,
})
export class FooterComponent {
  protected readonly year = new Date().getFullYear();
}
