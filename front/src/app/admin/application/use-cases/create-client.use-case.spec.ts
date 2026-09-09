import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { CreateClientUseCase } from './create-client.use-case';
import { ADMIN_REPOSITORY } from '../../domain/repositories/admin.repository';
import { createAdminRepositoryStub } from './testing/admin-repository.stub';

describe('CreateClientUseCase', () => {
  it('delega o input para o repositório e retorna o resultado', async () => {
    const result = {
      id: 'client-1',
      clientId: 'cid-1',
      clientSecret: 'segredo-unico',
      name: 'integracao-erp',
      permissionCodes: ['identity.admin'],
    };
    const repository = createAdminRepositoryStub({
      createClient: vi.fn().mockResolvedValue(result),
    });
    TestBed.configureTestingModule({
      providers: [{ provide: ADMIN_REPOSITORY, useValue: repository }],
    });

    const input = { name: 'integracao-erp', permissionCodes: ['identity.admin'] };
    const actual = await TestBed.inject(CreateClientUseCase).execute(input);

    expect(repository.createClient).toHaveBeenCalledWith(input);
    expect(actual).toEqual(result);
  });
});
