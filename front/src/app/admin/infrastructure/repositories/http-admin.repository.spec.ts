import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { HttpAdminRepository } from './http-admin.repository';

describe('HttpAdminRepository', () => {
  let repository: HttpAdminRepository;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(HttpAdminRepository);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('lockUser faz POST para /v1/admin/users/{id}/lock com o motivo', async () => {
    const promise = repository.lockUser('user-1', 'tentativas suspeitas');
    const req = httpMock.expectOne('/v1/admin/users/user-1/lock');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ reason: 'tentativas suspeitas' });
    req.flush({ message: 'ok' });
    await promise;
  });

  it('unlockUser faz POST para /v1/admin/users/{id}/unlock sem corpo relevante', async () => {
    const promise = repository.unlockUser('user-1');
    const req = httpMock.expectOne('/v1/admin/users/user-1/unlock');
    expect(req.request.method).toBe('POST');
    req.flush({ message: 'ok' });
    await promise;
  });

  it('createRole faz POST para /v1/admin/roles e mapeia a resposta', async () => {
    const promise = repository.createRole({ name: 'suporte', permissionCodes: ['identity.admin'] });
    const req = httpMock.expectOne('/v1/admin/roles');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ name: 'suporte', permissionCodes: ['identity.admin'] });
    req.flush({ roleId: 'role-1', name: 'suporte', permissionCodes: ['identity.admin'] });
    await expect(promise).resolves.toEqual({
      roleId: 'role-1',
      name: 'suporte',
      permissionCodes: ['identity.admin'],
    });
  });

  it('assignRole faz POST para /v1/admin/users/{userId}/roles/{roleId}', async () => {
    const promise = repository.assignRole('user-1', 'role-1');
    const req = httpMock.expectOne('/v1/admin/users/user-1/roles/role-1');
    expect(req.request.method).toBe('POST');
    req.flush({ message: 'ok' });
    await promise;
  });

  it('removeRole faz DELETE para /v1/admin/users/{userId}/roles/{roleId}', async () => {
    const promise = repository.removeRole('user-1', 'role-1');
    const req = httpMock.expectOne('/v1/admin/users/user-1/roles/role-1');
    expect(req.request.method).toBe('DELETE');
    req.flush({ message: 'ok' });
    await promise;
  });

  it('createClient faz POST para /v1/admin/clients e mapeia a resposta', async () => {
    const promise = repository.createClient({
      name: 'integracao-erp',
      permissionCodes: ['identity.admin'],
    });
    const req = httpMock.expectOne('/v1/admin/clients');
    expect(req.request.method).toBe('POST');
    req.flush({
      id: 'client-1',
      clientId: 'cid-1',
      clientSecret: 'segredo-unico',
      name: 'integracao-erp',
      permissionCodes: ['identity.admin'],
    });
    await expect(promise).resolves.toEqual({
      id: 'client-1',
      clientId: 'cid-1',
      clientSecret: 'segredo-unico',
      name: 'integracao-erp',
      permissionCodes: ['identity.admin'],
    });
  });
});
