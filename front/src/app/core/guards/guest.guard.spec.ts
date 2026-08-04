import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { vi } from 'vitest';
import { guestGuard } from './guest.guard';
import { AuthFacade } from '../../auth/application/facade/auth.facade';

describe('guestGuard', () => {
  function setup(isAuthenticated: boolean) {
    const urlTree = {} as ReturnType<Router['createUrlTree']>;
    const router = { createUrlTree: vi.fn().mockReturnValue(urlTree) };
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthFacade, useValue: { isAuthenticated: () => isAuthenticated } },
        { provide: Router, useValue: router },
      ],
    });
    return { router, urlTree };
  }

  it('permite acesso quando não autenticado', () => {
    setup(false);
    const result = TestBed.runInInjectionContext(() => guestGuard({} as never, {} as never));
    expect(result).toBe(true);
  });

  it('redireciona para /account quando já autenticado', () => {
    const { router, urlTree } = setup(true);
    const result = TestBed.runInInjectionContext(() => guestGuard({} as never, {} as never));
    expect(router.createUrlTree).toHaveBeenCalledWith(['/account']);
    expect(result).toBe(urlTree);
  });
});
