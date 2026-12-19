import { DatePipe } from '@angular/common';
import { inject, Pipe, PipeTransform } from '@angular/core';
import { DATE_FORMAT, LOCALE } from '../../core/config/locale.constants';
import { TimezoneService } from '../../core/services/timezone.service';

/** An instant from the API, shown as `dd/MM/yyyy` in the project's time zone. */
@Pipe({ name: 'dateBr' })
export class DateBrPipe implements PipeTransform {
  private readonly datePipe = new DatePipe(LOCALE);
  private readonly timezone = inject(TimezoneService);

  transform(value: Date | string | null | undefined): string {
    if (!value) return '';

    return this.datePipe.transform(value, DATE_FORMAT, this.timezone.offset(value)) ?? '';
  }
}
