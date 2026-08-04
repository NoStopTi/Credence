import { HttpErrorResponse } from '@angular/common/http';

const GENERIC_ERROR_MESSAGE = 'Não foi possível concluir a operação. Tente novamente.';

/**
 * Toda resposta de erro da API tem o formato { statusCode, message }
 * (ver .ai/rules/... e o middleware de exceção do backend). Extrai a
 * mensagem pt-BR já pronta para exibição, com fallback genérico.
 */
export function extractApiErrorMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse && typeof error.error?.message === 'string') {
    return error.error.message;
  }
  return GENERIC_ERROR_MESSAGE;
}

export function apiErrorStatus(error: unknown): number | null {
  return error instanceof HttpErrorResponse ? error.status : null;
}
