import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthFacade } from '../../../auth/application/facade/auth.facade';
import { LogoComponent } from '../../../shared/ui/logo/logo.component';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [RouterLink, LogoComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <header class="border-b border-border bg-bg">
      <div class="mx-auto flex h-16 max-w-6xl items-center justify-between px-4 sm:px-6">
        <a routerLink="/" class="flex items-center" aria-label="No Stop TI — página inicial">
          <app-logo [size]="26" />
        </a>

        <nav class="flex items-center gap-3">
          @if (authFacade.isAuthenticated()) {
            <span class="hidden text-sm text-text-muted sm:inline">
              Olá, {{ authFacade.session()?.name }}
            </span>
            <a
              routerLink="/account"
              class="rounded-xl px-3 py-2 text-sm font-medium text-text hover:bg-bg-subtle"
              >Painel</a
            >
            <a
              routerLink="/account/security"
              class="rounded-xl px-3 py-2 text-sm font-medium text-text hover:bg-bg-subtle"
              >Segurança</a
            >
            @if (authFacade.isAdmin()) {
              <a
                routerLink="/admin"
                class="rounded-xl px-3 py-2 text-sm font-medium text-text hover:bg-bg-subtle"
                >Admin</a
              >
            }
            <button
              type="button"
              (click)="logout()"
              class="rounded-xl border border-border px-4 py-2 text-sm font-medium text-text hover:bg-bg-subtle"
            >
              Sair
            </button>
          } @else {
            <a
              routerLink="/auth/login"
              class="rounded-xl border border-border px-4 py-2 text-sm font-medium text-text hover:bg-bg-subtle"
              >Entrar</a
            >
            <a
              routerLink="/auth/register"
              class="rounded-xl bg-primary px-4 py-2 text-sm font-semibold text-white hover:bg-primary-hover"
              >Criar conta</a
            >
          }
        </nav>
      </div>
    </header>
  `,
})
export class HeaderComponent {
  protected readonly authFacade = inject(AuthFacade);
  private readonly router = inject(Router);

  protected logout(): void {
    this.authFacade.logout();
    void this.router.navigate(['/']);
  }
}
