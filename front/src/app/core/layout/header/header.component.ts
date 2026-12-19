import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthFacade } from '../../../auth/application/facade/auth.facade';
import { LogoComponent } from '../../../shared/ui/logo/logo.component';
import { ThemeToggleComponent } from '../../../shared/theme/theme-toggle.component';
import {
  HEADER_BUTTON_CLASS,
  HEADER_ICON_BUTTON_CLASS,
  HEADER_LABELS,
  HEADER_LINK_CLASS,
  HEADER_PRIMARY_BUTTON_CLASS,
  HEADER_SURFACE_CLASS,
  MOBILE_MENU_ID,
} from './header.constants';

/**
 * Cabeçalho mobile-first. Autenticado, são até 3 destinos + saudação + tema + sair — o suficiente
 * para estourar a largura de um telefone numa única linha. Abaixo de `sm` os destinos viram um
 * painel vertical atrás do botão de menu; o botão de tema fica sempre visível, porque quem
 * depende do alto contraste precisa dele antes de conseguir ler o resto da tela.
 */
@Component({
  selector: 'app-header',
  standalone: true,
  imports: [RouterLink, LogoComponent, ThemeToggleComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <header [class]="surfaceClass">
      <div class="mx-auto flex h-16 max-w-6xl items-center gap-3 px-4 sm:px-6">
        <a routerLink="/" class="flex min-w-0 items-center" [attr.aria-label]="labels.home">
          <app-logo class="min-w-0" [height]="26" tone="ink" />
        </a>

        <nav class="ml-auto flex shrink-0 items-center gap-2 sm:gap-3">
          @if (authFacade.isAuthenticated()) {
            <span class="hidden text-sm text-ink-muted lg:inline">
              {{ labels.greeting }}, {{ authFacade.session()?.name }}
            </span>

            <div class="hidden items-center gap-2 sm:flex">
              <a routerLink="/account" [class]="linkClass">{{ labels.panel }}</a>
              <a routerLink="/account/profile" [class]="linkClass">{{ labels.profile }}</a>
              <a routerLink="/account/security" [class]="linkClass">{{ labels.security }}</a>
              @if (authFacade.isAdmin()) {
                <a routerLink="/admin" [class]="linkClass">{{ labels.admin }}</a>
              }
            </div>

            <app-theme-toggle tone="ink" />

            <button
              type="button"
              (click)="logout()"
              class="hidden sm:flex"
              [class]="buttonClass"
            >
              {{ labels.logout }}
            </button>
          } @else {
            <app-theme-toggle tone="ink" />
            <a routerLink="/auth/login" class="hidden sm:flex" [class]="buttonClass">{{
              labels.login
            }}</a>
            <a routerLink="/auth/register" class="hidden sm:flex" [class]="primaryButtonClass">{{
              labels.register
            }}</a>
          }

          <button
            type="button"
            (click)="toggleMenu()"
            [attr.aria-label]="menuLabel()"
            [attr.aria-expanded]="isMenuOpen()"
            [attr.aria-controls]="mobileMenuId"
            [class]="iconButtonClass"
          >
            <svg
              aria-hidden="true"
              xmlns="http://www.w3.org/2000/svg"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              stroke-width="2"
              stroke-linecap="round"
              class="h-5 w-5"
            >
              @if (isMenuOpen()) {
                <path d="M18 6 6 18M6 6l12 12" />
              } @else {
                <path d="M3 6h18M3 12h18M3 18h18" />
              }
            </svg>
          </button>
        </nav>
      </div>

      @if (isMenuOpen()) {
        <nav
          [id]="mobileMenuId"
          class="border-t border-ink-border px-4 pb-4 pt-2 sm:hidden"
          [attr.aria-label]="labels.openMenu"
        >
          <ul class="flex flex-col gap-1">
            @if (authFacade.isAuthenticated()) {
              <li>
                <a routerLink="/account" (click)="closeMenu()" [class]="linkClass">{{
                  labels.panel
                }}</a>
              </li>
              <li>
                <a routerLink="/account/profile" (click)="closeMenu()" [class]="linkClass">{{
                  labels.profile
                }}</a>
              </li>
              <li>
                <a routerLink="/account/security" (click)="closeMenu()" [class]="linkClass">{{
                  labels.security
                }}</a>
              </li>
              @if (authFacade.isAdmin()) {
                <li>
                  <a routerLink="/admin" (click)="closeMenu()" [class]="linkClass">{{
                    labels.admin
                  }}</a>
                </li>
              }
              <li>
                <button type="button" (click)="logout()" class="w-full" [class]="linkClass">
                  {{ labels.logout }}
                </button>
              </li>
            } @else {
              <li>
                <a routerLink="/auth/login" (click)="closeMenu()" [class]="linkClass">{{
                  labels.login
                }}</a>
              </li>
              <li>
                <a routerLink="/auth/register" (click)="closeMenu()" [class]="linkClass">{{
                  labels.register
                }}</a>
              </li>
            }
          </ul>
        </nav>
      }
    </header>
  `,
})
export class HeaderComponent {
  protected readonly authFacade = inject(AuthFacade);
  private readonly router = inject(Router);

  protected readonly labels = HEADER_LABELS;
  protected readonly surfaceClass = HEADER_SURFACE_CLASS;
  protected readonly mobileMenuId = MOBILE_MENU_ID;
  protected readonly linkClass = HEADER_LINK_CLASS;
  protected readonly buttonClass = HEADER_BUTTON_CLASS;
  protected readonly primaryButtonClass = HEADER_PRIMARY_BUTTON_CLASS;
  protected readonly iconButtonClass = HEADER_ICON_BUTTON_CLASS;

  protected readonly isMenuOpen = signal(false);

  protected readonly menuLabel = computed(() =>
    this.isMenuOpen() ? HEADER_LABELS.closeMenu : HEADER_LABELS.openMenu,
  );

  protected toggleMenu(): void {
    this.isMenuOpen.update((open) => !open);
  }

  protected closeMenu(): void {
    this.isMenuOpen.set(false);
  }

  protected async logout(): Promise<void> {
    this.closeMenu();
    await this.authFacade.logout();
    await this.router.navigate(['/']);
  }
}
