import { TestBed } from '@angular/core/testing';
import { TimezoneService } from '../../core/services/timezone.service';
import { BrlPipe } from './brl.pipe';
import { DateBrPipe } from './date-br.pipe';
import { DateTimeBrPipe } from './date-time-br.pipe';

const run = <T>(factory: () => T): T => TestBed.runInInjectionContext(factory);
// The currency symbol is followed by a non-breaking space.
const plain = (text: string) => text.replace(/\u00a0/g, ' ');

describe('Brazilian format', () => {
  it('formats money', () => {
    const pipe = new BrlPipe();

    for (const empty of [null, undefined, 0]) expect(plain(pipe.transform(empty))).toBe('R$ 0,00');

    expect(plain(pipe.transform(1234.56))).toBe('R$ 1.234,56');
    expect(plain(pipe.transform(-1234.56))).toBe('-R$ 1.234,56');
  });

  it('shows dates in Brasília time, crossing midnight', () => {
    const pipe = run(() => new DateBrPipe());

    expect(pipe.transform('2026-03-10T02:00:00Z')).toBe('09/03/2026');
    expect(pipe.transform(null)).toBe('');
  });

  it('shows date and time with leading zeros', () => {
    const pipe = run(() => new DateTimeBrPipe());

    expect(pipe.transform('2026-03-05T11:07:00Z')).toBe('05/03/2026 08:07');
  });

  it('follows the daylight saving time that was in force at the date', () => {
    const timezone = TestBed.inject(TimezoneService);

    expect(timezone.offset('2018-12-19T15:00:00Z')).toBe('-0200');
    expect(timezone.offset('2026-12-19T15:00:00Z')).toBe('-0300');
    expect(timezone.toBrasilia('2018-12-19T15:00:00Z').getHours()).toBe(13);
    expect(timezone.toBrasilia('2026-12-19T15:00:00Z').getHours()).toBe(12);
  });
});
