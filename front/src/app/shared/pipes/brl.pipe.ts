import { CurrencyPipe } from '@angular/common';
import { Pipe, PipeTransform } from '@angular/core';
import { CURRENCY_CODE, CURRENCY_DIGITS, LOCALE } from '../../core/config/locale.constants';

/** Money as `R$ 0,00`. */
@Pipe({ name: 'brl' })
export class BrlPipe implements PipeTransform {
  private readonly currencyPipe = new CurrencyPipe(LOCALE);

  transform(value: number | string | null | undefined): string {
    const amount = Number(value ?? 0);

    return (
      this.currencyPipe.transform(amount, CURRENCY_CODE, 'symbol', CURRENCY_DIGITS, LOCALE) ?? ''
    );
  }
}
