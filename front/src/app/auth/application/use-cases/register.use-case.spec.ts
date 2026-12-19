import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { RegisterUseCase } from './register.use-case';
import { AUTH_REPOSITORY, type AuthRepository } from '../../domain/repositories/auth.repository';

describe('RegisterUseCase', () => {
  it('delega para o repositório e retorna o resultado', async () => {
    const repository: Partial<AuthRepository> = {
      register: vi.fn().mockResolvedValue({ userId: '1', email: 'a@x.com', name: 'A' }),
    };
    TestBed.configureTestingModule({
      providers: [{ provide: AUTH_REPOSITORY, useValue: repository }],
    });

    const useCase = TestBed.inject(RegisterUseCase);
    const result = await useCase.execute({ name: 'A', email: 'a@x.com', password: 'Abc123!@' });

    expect(repository.register).toHaveBeenCalledWith({
      name: 'A',
      email: 'a@x.com',
      password: 'Abc123!@',
    });
    expect(result).toEqual({ userId: '1', email: 'a@x.com', name: 'A' });
  });
});
