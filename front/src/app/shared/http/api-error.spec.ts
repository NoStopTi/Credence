import { HttpErrorResponse } from '@angular/common/http';
import { apiErrorStatus, extractApiErrorMessage } from './api-error';

describe('api-error', () => {
  it('extractApiErrorMessage retorna a mensagem da API quando presente', () => {
    const error = new HttpErrorResponse({
      status: 409,
      error: { statusCode: 409, message: 'Já existe.' },
    });
    expect(extractApiErrorMessage(error)).toBe('Já existe.');
  });

  it('extractApiErrorMessage retorna mensagem genérica para erros não reconhecidos', () => {
    expect(extractApiErrorMessage(new Error('boom'))).toBe(
      'Não foi possível concluir a operação. Tente novamente.',
    );
  });

  it('apiErrorStatus retorna o status HTTP quando é um HttpErrorResponse', () => {
    const error = new HttpErrorResponse({ status: 404 });
    expect(apiErrorStatus(error)).toBe(404);
  });

  it('apiErrorStatus retorna null para erros que não são HttpErrorResponse', () => {
    expect(apiErrorStatus(new Error('boom'))).toBeNull();
  });
});
