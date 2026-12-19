import { DatePipe } from '@angular/common';
import { inject, Pipe, PipeTransform } from '@angular/core';
import { DATE_TIME_FORMAT, LOCALE } from '../../core/config/locale.constants';
import { TimezoneService } from '../../core/services/timezone.service';

/** An instant from the API, shown as `dd/MM/yyyy HH:mm` in the project's time zone. */
@Pipe({ name: 'dateTimeBr' })
export class DateTimeBrPipe implements PipeTransform {
  private readonly datePipe = new DatePipe(LOCALE);
  private readonly timezone = inject(TimezoneService);

  transform(value: Date | string | null | undefined): string {
    if (!value) return '';

    return this.datePipe.transform(value, DATE_TIME_FORMAT, this.timezone.offset(value)) ?? '';
  }
}
