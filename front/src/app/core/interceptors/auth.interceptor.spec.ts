import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { vi } from 'vitest';
import { authInterceptor } from './auth.interceptor';
import { AuthFacade } from '../../auth/application/facade/auth.facade';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let authFacade: {
    getAccessToken: ReturnType<typeof vi.fn>;
    refreshAccessToken: ReturnType<typeof vi.fn>;
  };
  let router: { navigate: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    authFacade = { getAccessToken: vi.fn(), refreshAccessToken: vi.fn() };
    router = { navigate: vi.fn() };

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: AuthFacade, useValue: authFacade },
        { provide: Router, useValue: router },
      ],
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('anexa o Authorization header quando há access token', async () => {
    authFacade.getAccessToken.mockReturnValue('token-abc');
    const promise = firstValueFrom(http.get('/v1/account'));
    const req = httpMock.expectOne('/v1/account');
    expect(req.request.headers.get('Authorization')).toBe('Bearer token-abc');
    req.flush({});
    await promise;
  });

  it('não anexa Authorization quando não há access token', async () => {
    authFacade.getAccessToken.mockReturnValue(null);
    const promise = firstValueFrom(http.get('/v1/auth/login'));
    const req = httpMock.expectOne('/v1/auth/login');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
    await promise;
  });

  it('em 401 tenta refresh e reexecuta a requisição original', async () => {
    authFacade.getAccessToken.mockReturnValue('expired-token');
    authFacade.refreshAccessToken.mockResolvedValue('new-token');

    const promise = firstValueFrom(http.get('/v1/account'));

    const firstReq = httpMock.expectOne('/v1/account');
    firstReq.flush({ message: 'expirado' }, { status: 401, statusText: 'Unauthorized' });

    // deixa a Promise do refresh (convertida em Observable via from()) resolver
    await Promise.resolve();
    await Promise.resolve();

    const retriedReq = httpMock.expectOne('/v1/account');
    expect(retriedReq.request.headers.get('Authorization')).toBe('Bearer new-token');
    retriedReq.flush({ ok: true });

    expect(await promise).toEqual({ ok: true });
  });

  it('em 401 sem conseguir refresh, redireciona para login e propaga o erro', async () => {
    authFacade.getAccessToken.mockReturnValue('expired-token');
    authFacade.refreshAccessToken.mockResolvedValue(null);

    const promise = firstValueFrom(http.get('/v1/account'));
    const req = httpMock.expectOne('/v1/account');
    req.flush({ message: 'expirado' }, { status: 401, statusText: 'Unauthorized' });

    await expect(promise).rejects.toBeTruthy();
    expect(router.navigate).toHaveBeenCalledWith(['/auth/login']);
  });

  it('não tenta refresh quando o próprio /auth/refresh retorna 401', async () => {
    authFacade.getAccessToken.mockReturnValue('expired-token');

    const promise = firstValueFrom(http.post('/v1/auth/refresh', { token: 'x' }));
    const req = httpMock.expectOne('/v1/auth/refresh');
    req.flush({ message: 'inválido' }, { status: 401, statusText: 'Unauthorized' });

    await expect(promise).rejects.toBeTruthy();
    expect(authFacade.refreshAccessToken).not.toHaveBeenCalled();
  });
});
