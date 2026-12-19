import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { vi } from 'vitest';
import { permissionGuard } from './permission.guard';
import { AuthFacade } from '../../auth/application/facade/auth.facade';

const REQUIRED = 'sample.view';

describe('permissionGuard', () => {
  function run(isAuthenticated: boolean, permissions: readonly string[]) {
    const router = { createUrlTree: vi.fn((commands: string[]) => commands.join('')) };
    TestBed.configureTestingModule({
      providers: [
        {
          provide: AuthFacade,
          useValue: {
            isAuthenticated: () => isAuthenticated,
            hasPermission: (code: string) => permissions.includes(code),
          },
        },
        { provide: Router, useValue: router },
      ],
    });
    return TestBed.runInInjectionContext(() =>
      permissionGuard(REQUIRED)({} as never, {} as never),
    );
  }

  it('redireciona para o login quando não há sessão', () => {
    expect(run(false, [])).toBe('/auth/login');
  });

  it('redireciona para o painel quando falta a permissão', () => {
    expect(run(true, ['other.view'])).toBe('/account');
  });

  it('permite acesso quando a sessão tem a permissão', () => {
    expect(run(true, [REQUIRED])).toBe(true);
  });
});
